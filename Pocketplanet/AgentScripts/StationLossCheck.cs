using System.Collections; using System.IO; using System.Linq; using System.Text;
using Buildings; using Citizens; using System.Reflection; using PocketPlanet.Planet; using UnityEngine; using Object=UnityEngine.Object;
// Lets the starting city work for ten minutes, then adds homes, a fire station and a fire. The report goes to Temp/station-loss.txt.
public static class StationLossCheck
{
	static readonly StringBuilder log=new(); static float t0;
	static void Say(string s){log.AppendLine($"{Time.time-t0,6:0} {s}");File.WriteAllText("Temp/station-loss.txt",log.ToString());}
	const BindingFlags Any=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
	static System.Type T(string name)=>typeof(Building).Assembly.GetType(name,true);
	static object Get(object from,string path){ foreach(var name in path.Split('.')){ if(from==null) return null; object next=null; for(var t=from.GetType();t!=null;t=t.BaseType){ if(t.GetProperty(name,Any|BindingFlags.DeclaredOnly) is {} p){next=p.GetValue(from);break;} if(t.GetField(name,Any|BindingFlags.DeclaredOnly) is {} f){next=f.GetValue(from);break;} } from=next; } return from; }
	static string Report(object of)=>((string)T("Citizens.Jobs.StaffReport").GetMethods(Any).First(m=>m.Name=="Of"&&m.GetParameters()[0].ParameterType.IsInstanceOfType(of)).Invoke(null,new[]{of})).Trim();
	static string State(){ var s="";
		foreach(var b in Object.FindObjectsByType<Building>()) if(Get(b,"Staff.Posts") is IEnumerable posts) foreach(var post in posts) s+=$"\n        {b.name} inside={b.PeopleInside.Count} {Report(b)} trading={Get(b,"Trading")} relief={Get(post,"Relief")!=null} extra={Get(post,"ExtraShifts")}";
		foreach(var p in WorldObjects.People) if(p is Citizen_Civilian c) s+=$"\n        {c.name}: {Report(c)} wealth={Get(c,"Wealth.Level")} mood={c.mood.Happiness} in={c.inBuilding} act={c.CurrentAction?.GetType().Name}";
		return s+$"\n        city mood {Get(GameHandler.Instance,"Mood.Happiness")}, crew {WorldObjects.People.Count(p=>p is Citizen_PublicServant)}";}
	static Building Put(string path,float arc){ var g=Object.Instantiate(path==null?GameHandler.Instance.SmallHouses[0]:Resources.LoadAll<GameObject>("Buildings").First(p=>p.name==path), PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc,0)),Quaternion.identity); return g.GetComponent<Building>(); }
	static IEnumerator Wait(float s){float end=Time.time+s; while(Time.time<end) yield return null;}
	public static string Run(){ log.Clear(); File.Delete("Temp/station-loss.txt"); File.Delete("Temp/station-loss-crew.png"); GameHandler.Instance.StartCoroutine(Live()); return "Started, see Temp/station-loss.txt"; }
	static IEnumerator Live()
	{
		Time.timeScale=10; yield return Wait(5);
		var frame=PlanetHost.Active.Planet.Frame; var land=new LandMap(PlanetHost.Active.Planet.Surface.Profile);
		float At(Component c)=>frame.ToCoord(c.transform.position).Arc; string Spot(Component c)=>$"{At(c):0.0} (continent {land.ContinentAt(At(c))})";
		var town=Object.FindObjectsByType<Building_Normal_Residence>()[0]; int away=land.ContinentAt(0);
		var here=Put("SubwayStation",15.8f); var there=Put("SubwayStation",45f); Put("PowerPlant",46.5f); Put("WaterPlant",47.8f); var shop=Put("Building_Normal_Store_Donut",1.5f); yield return Wait(2);
		Say($"town {Spot(town)}, town station {Spot(here)}, far station {Spot(there)}, shop {Spot(shop)}, people {WorldObjects.People.Count}");
		for(int round=1;round<=2;round++){
			object job=null; for(int i=0;i<60&&job==null;i++){ yield return Wait(1); job=Get(shop,"Staff.Posts") is IEnumerable posts ? Get(posts.Cast<object>().First(),"Worker") : null; }
			if(job==null){ Say($"round {round}: nobody hired"+State()); break; }
			var person=(CitizenBehaviour)Get(job,"Person"); Say($"round {round}: hired {person.name}");
			if(round==2){ for(int i=0;i<240&&!(bool)Get(job,"AtWork");i++) yield return Wait(1); Say($"at work={Get(job,"AtWork")} trading={Get(shop,"Trading")}"); }
			here.Kill(); float lost=Time.time; Say("town station destroyed");
			for(int i=0;i<(round==1?120:420)&&Get(person,"Job")==job;i++) yield return Wait(1);
			Say($"after {Time.time-lost:0} s: still has job={Get(person,"Job")==job} sign={shop.GetComponentsInChildren<Transform>().Any(t=>t.name=="Vacancy sign")} trading={Get(shop,"Trading")}"+State());
			here=Put("SubwayStation",15.8f); Say("town station rebuilt"); }
		Time.timeScale=1; Say("DONE");
	}
	static IEnumerator Shoot(Component at,string file)
	{
		yield return null;
		var cam=new GameObject("cam").AddComponent<Camera>(); cam.CopyFrom(Camera.main); cam.cullingMask=~0; cam.orthographic=true; cam.orthographicSize=.75f;
		cam.transform.SetPositionAndRotation(at.transform.position+at.transform.up*.45f+Vector3.back*10,at.transform.rotation);
		int w=1000,h=1000; cam.aspect=1; var rt=new RenderTexture(w,h,24); cam.targetTexture=rt; cam.Render(); RenderTexture.active=rt;
		var t=new Texture2D(w,h,TextureFormat.RGB24,false); t.ReadPixels(new Rect(0,0,w,h),0,0); t.Apply(); File.WriteAllBytes(file,t.EncodeToPNG()); RenderTexture.active=null; Object.Destroy(cam.gameObject);
	}
}

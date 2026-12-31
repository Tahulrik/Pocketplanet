using System.Collections; using System.IO; using System.Linq; using System.Text;
using Buildings; using Citizens; using System.Reflection; using PocketPlanet.Planet; using UnityEngine; using Object=UnityEngine.Object;
// Lets the starting city work for ten minutes, then adds homes, a fire station and a fire. The report goes to Temp/jobs.txt.
public static class JobCheck
{
	static readonly StringBuilder log=new(); static float t0;
	static void Say(string s){log.AppendLine($"{Time.time-t0,6:0} {s}");File.WriteAllText("Temp/jobs.txt",log.ToString());}
	const BindingFlags Any=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
	static System.Type T(string name)=>typeof(Building).Assembly.GetType(name,true);
	static object Get(object from,string path){ foreach(var name in path.Split('.')){ if(from==null) return null; object next=null; for(var t=from.GetType();t!=null;t=t.BaseType){ if(t.GetProperty(name,Any|BindingFlags.DeclaredOnly) is {} p){next=p.GetValue(from);break;} if(t.GetField(name,Any|BindingFlags.DeclaredOnly) is {} f){next=f.GetValue(from);break;} } from=next; } return from; }
	static string Report(object of)=>((string)T("Citizens.Jobs.StaffReport").GetMethods(Any).First(m=>m.Name=="Of"&&m.GetParameters()[0].ParameterType.IsInstanceOfType(of)).Invoke(null,new[]{of})).Trim();
	static string State(){ var s="";
		foreach(var b in Object.FindObjectsByType<Building>()) if(Get(b,"Staff.Posts") is IEnumerable posts) foreach(var post in posts) s+=$"\n        {b.name} inside={b.PeopleInside.Count} {Report(b)} trading={Get(b,"Trading")} relief={Get(post,"Relief")!=null} extra={Get(post,"ExtraShifts")}";
		foreach(var p in WorldObjects.People) if(p is Citizen_Civilian c) s+=$"\n        {c.name}: {Report(c)} money={c.stats.MoneyAmount:0} mood={c.mood.Happiness} in={c.inBuilding} act={c.CurrentAction?.GetType().Name}";
		return s+$"\n        city mood {Get(GameHandler.Instance,"Mood.Happiness")}, crew {WorldObjects.People.Count(p=>p is Citizen_PublicServant)}";}
	static Building Put(string path,float arc){ var g=Object.Instantiate(path==null?GameHandler.Instance.SmallHouses[0]:Resources.LoadAll<GameObject>("Buildings").First(p=>p.name==path), PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc,0)),Quaternion.identity); return g.GetComponent<Building>(); }
	static IEnumerator Wait(float s){float end=Time.time+s; while(Time.time<end) yield return null;}
	public static string Run(){ log.Clear(); File.Delete("Temp/jobs.txt"); File.Delete("Temp/jobs-crew.png"); GameHandler.Instance.StartCoroutine(Live()); return "Started, see Temp/jobs.txt"; }
	static IEnumerator Live()
	{
		t0=Time.time; Time.timeScale=10;
		Application.logMessageReceived+=(m,st,ty)=>{ if(ty is LogType.Exception or LogType.Error) Say("ERROR "+m+" "+st.Split('\n')[0]); };
		var shop=Object.FindObjectsByType<Building_Normal_Service_Store>()[0]; float a=PlanetHost.Active.Planet.Frame.ToCoord(shop.transform.position).Arc;
		yield return Wait(1); Time.timeScale=1; yield return Shoot(shop,"Temp/jobs-sign.png"); Time.timeScale=10;
		Say("start"+State());
		for(int i=0;i<4;i++){ yield return Wait(60); Say("starting city"+State()); }
		yield return Wait(360); Say("ten minutes in"+State());
		var station=Put("Special_Building_BrandStation",a+3); yield return Wait(200); Say("fire station built"+State());
		for(int i=0;i<4;i++) Put(null,a-3-i*.8f); yield return Wait(120); Say("four homes built"+State());
		shop.StartFire(); float f=Time.time; while(shop!=null&&shop.IsOnFire&&Time.time<f+120){ yield return null; if(Object.FindAnyObjectByType<Citizen_PublicServant_FireFighter>() is {} crew && Vector2.Distance(crew.transform.position,shop.transform.position)<1.6f && !File.Exists("Temp/jobs-crew.png")){Time.timeScale=1; yield return Shoot(crew,"Temp/jobs-crew.png"); Time.timeScale=10;} }
		Say($"fire out after {Time.time-f:0}"+State());
		for(int i=0;i<4;i++){yield return Wait(120); Say("later"+State());}
		var food=Put("Building_Normal_Store_Donut",a+5); for(int i=0;i<3;i++) Put(null,a+6+i*.8f); yield return Wait(60); Say("doughnut shop"+State());
		var factory=Put("Factory",a+9.5f); yield return Wait(5); Say("factory in range: doughnuts trading="+Get(food,"Trading"));
		factory.StartFire(); yield return Wait(2); var baker=Get(food,"Staff") is {} staff ? (Citizen_Civilian)Get(((IEnumerable)Get(staff,"Posts")).Cast<object>().First(),"Worker.Person") : null; float money=baker!=null?baker.stats.MoneyAmount:0; yield return Wait(3);
		Say($"factory on fire={factory.IsOnFire}: doughnuts trading={Get(food,"Trading")} wage earned={(baker!=null?baker.stats.MoneyAmount-money:-1)}"); factory.StopFire(); yield return Wait(1); Say("fire out: doughnuts trading="+Get(food,"Trading"));
		station.Kill(); yield return Wait(8); Say("station demolished"+State()); Time.timeScale=1; Say("DONE");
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

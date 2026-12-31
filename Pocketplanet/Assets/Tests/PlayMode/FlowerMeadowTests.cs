#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class FlowerMeadowTests
    {
        sealed class Plot : IPlanetOccupant
        {
            public string Id => "Plot";
            public OccupantKind Kind => OccupantKind.Prop;
            public IReadOnlyCollection<string> Tags => new string[0];
        }

        [UnityTest]
        public IEnumerator FlowersFollowTheMoodAndGiveWayToWhateverIsBuilt()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(1);
            PlanetHost.Active.GetComponent<WorldMoodController>().enabled = false;
            var meadow = Object.FindAnyObjectByType<FlowerMeadow>();
            var mesh = meadow.GetComponentInChildren<MeshFilter>().sharedMesh;

            meadow.Apply(1);
            yield return null;
            int blooming = mesh.vertexCount;
            Assert.Greater(blooming, 0, "A happy planet blooms");

            var surface = PlanetHost.Active.Planet.Surface;
            var plot = new Plot();
            var row = surface.Row(SurfaceRow.Back);
            Assert.IsTrue(row.TryAdd(plot, FlowerSpot(mesh, row)), "Flowers leave the ground free");
            yield return null;
            Assert.Less(mesh.vertexCount, blooming, "Built over");
            row.Remove(plot);
            yield return null;
            Assert.AreEqual(blooming, mesh.vertexCount, "Grown back");

            meadow.Apply(0);
            yield return null;
            Assert.AreEqual(0, mesh.vertexCount, "Gone when the mood drops");
        }

        static ArcRange FlowerSpot(Mesh mesh, OccupancyTrack row)
        {
            var frame = PlanetHost.Active.Planet.Frame;
            foreach (var vertex in mesh.vertices)
            {
                var range = ArcRange.Centered(frame.ToCoord((Vector2)vertex + frame.Center).Arc, 0.2f, frame.Circumference);
                if (row.IsFree(range))
                    return range;
            }
            Assert.Fail("No free flower spot");
            return default;
        }
    }
}
#endif

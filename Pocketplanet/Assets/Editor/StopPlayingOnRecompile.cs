using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

// Reloading scripts empties every field Unity does not serialize, so a game that kept running would throw
// null references every frame.
[InitializeOnLoad]
static class StopPlayingOnRecompile
{
    static StopPlayingOnRecompile() => CompilationPipeline.compilationStarted += _ => Stop();

    static void Stop()
    {
        if (!EditorApplication.isPlaying)
            return;
        Debug.Log("Scripts changed, so Play Mode stops before they reload.");
        EditorApplication.ExitPlaymode();
    }
}

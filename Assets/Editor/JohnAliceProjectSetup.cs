#if UNITY_EDITOR
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.SceneManagement; using System.IO;
[InitializeOnLoad] public static class JohnAliceProjectSetup {
 const string ScenePath="Assets/Scenes/Main.unity";
 static JohnAliceProjectSetup(){ EditorApplication.delayCall+=EnsureScene; }
 [MenuItem("John & Alice/Создать игровую сцену")]
 public static void EnsureScene(){ if(File.Exists(ScenePath))return; Directory.CreateDirectory("Assets/Scenes"); var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single); var root=new GameObject("JOHN_AND_ALICE_RUNTIME"); root.AddComponent<RuntimeGameSetup>(); EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.Refresh(); Debug.Log("Сцена Main.unity создана автоматически."); }
 public static void BuildAndroid(){
  EnsureScene();
  PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.studio.johnalice");
  PlayerSettings.productName="JOHN & ALICE: LIFE OF CRIME";
  PlayerSettings.companyName="JohnAliceStudio";
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
  PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
  Directory.CreateDirectory("Build");
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName="Build/JohnAlice.apk",target=BuildTarget.Android,options=BuildOptions.None});
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Android build failed: "+report.summary.result);
 }
 [MenuItem("John & Alice/Собрать Android APK")]
 public static void BuildApk(){ EnsureScene(); EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android); PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.studio.johnalice"); PlayerSettings.productName="JOHN & ALICE: LIFE OF CRIME"; PlayerSettings.companyName="JohnAliceStudio"; PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64; PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP); PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation; EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}; Directory.CreateDirectory("Build"); var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName="Build/JohnAlice.apk",target=BuildTarget.Android,options=BuildOptions.None}); Debug.Log("Android build result: "+report.summary.result+"; APK: Build/JohnAlice.apk"); }
}
#endif

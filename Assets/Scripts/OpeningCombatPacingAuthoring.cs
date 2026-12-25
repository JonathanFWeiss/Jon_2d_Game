#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Scoped response to real title-created opening sword and boss
/// trials. Keeps old shared boss, all progression IDs and terrain intact.</summary>
public static class OpeningCombatPacingAuthoring
{
    const string Source="Assets/Prefabs/Enemies/StackWarrior.prefab",Variant="Assets/Prefabs/Enemies/FirstStackCaptain.prefab";
    [MenuItem("Tools/Adventure QA/Polish Introductory Combat Pacing")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var original=AssetDatabase.LoadAssetAtPath<GameObject>(Source);var beaconPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(original==null||original.GetComponent<BossBase>().hp!=30||beaconPrefab==null||art==null||font==null||outline==null||AssetDatabase.LoadAssetAtPath<GameObject>(Variant)!=null){Debug.LogError("Expected untouched 30-HP shared boss, original beacon art and no existing captain variant.");return;}
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","OpeningCombatPacing-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy("Assets/Scenes/CastleStart.unity",Path.Combine(backup,"CastleStart.unity"),false);File.Copy("Assets/Scenes/Castle3.unity",Path.Combine(backup,"Castle3.unity"),false);File.Copy(Source,Path.Combine(backup,"StackWarrior.prefab"),false);
        try
        {
            // Create a distinct variant in the original boss scene, not an edit to
            // the shared source used by the old CastleStart encounter/reference.
            var arena=EditorSceneManager.OpenScene("Assets/Scenes/Castle3.unity",OpenSceneMode.Single);
            var gauntlet=All<EnemyGauntletRoom>(arena).Single(g=>new SerializedObject(g).FindProperty("completionLogKey").stringValue=="castle3-first-stack");
            var gauntletSO=new SerializedObject(gauntlet);var wave=gauntletSO.FindProperty("waves").GetArrayElementAtIndex(0).FindPropertyRelative("enemies").GetArrayElementAtIndex(0);
            if(wave.FindPropertyRelative("enemyPrefab").objectReferenceValue!=original||wave.FindPropertyRelative("count").intValue!=1||All<Checkpoint>(arena).Any())throw new InvalidOperationException("Unexpected first duel or checkpoint configuration.");
            Physics2D.SyncTransforms();var limit=gauntlet.GetComponent<Collider2D>().bounds;
            var floor=Physics2D.Raycast(new Vector2(-57.4f,4.8f),Vector2.down,4,LayerMask.GetMask("Ground"));
            if(floor.collider==null||Mathf.Abs(floor.point.y-1)>.1f||-57.4f+2f>=limit.min.x)throw new InvalidOperationException("Proposed rest not on safe ground outside actual gauntlet: floor="+floor.point+", arena="+limit);
            GameObject copy=(GameObject)PrefabUtility.InstantiatePrefab(original,arena);
            try
            {
                copy.name="FirstStackCaptain";var boss=copy.GetComponent<BossBase>();var settings=new SerializedObject(boss);
                settings.FindProperty("hp").intValue=10;settings.FindProperty("contactPushbackImpulse").vector2Value=new Vector2(6,6);settings.FindProperty("contactDamageCooldown").floatValue=1.3f;
                settings.FindProperty("attackColliderActivationDelay").floatValue=.55f;settings.FindProperty("jumpAttackImpulse").vector2Value=new Vector2(5,21);
                settings.FindProperty("groundChargeAcceleration").floatValue=16;settings.FindProperty("groundChargeMaxSpeed").floatValue=8;
                settings.FindProperty("stopHorizontalVelocityAfterGroundCharge").boolValue=true;
                var phases=settings.FindProperty("phases");phases.arraySize=2;
                StepPhase(phases.GetArrayElementAtIndex(0),"The Captain",1,Color.white,new[]{(BossBase.BossBehaviorState.Idle,.85f),(BossBase.BossBehaviorState.Attack,1f),(BossBase.BossBehaviorState.Recovery,1.6f),(BossBase.BossBehaviorState.Idle,.85f),(BossBase.BossBehaviorState.JumpAttack,.95f),(BossBase.BossBehaviorState.Recovery,1.65f)});
                StepPhase(phases.GetArrayElementAtIndex(1),"Last Parade",.5f,new Color(1,.67f,.35f),new[]{(BossBase.BossBehaviorState.Idle,.95f),(BossBase.BossBehaviorState.GroundCharge,1.35f),(BossBase.BossBehaviorState.Recovery,1.55f),(BossBase.BossBehaviorState.Idle,.85f),(BossBase.BossBehaviorState.Attack,1f),(BossBase.BossBehaviorState.Recovery,1.4f),(BossBase.BossBehaviorState.Idle,.85f),(BossBase.BossBehaviorState.JumpAttack,1.05f),(BossBase.BossBehaviorState.Recovery,1.55f)});
                settings.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(boss);
                copy.AddComponent<FirstStackCaptainRules>();
                var variant=PrefabUtility.SaveAsPrefabAsset(copy,Variant,out bool made);
                if(!made||variant==null||variant.GetComponent<BossBase>().hp!=10||variant.GetComponent<FirstStackCaptainRules>()==null||PrefabUtility.GetPrefabAssetType(variant)!=PrefabAssetType.Variant)throw new InvalidOperationException("Expected a separate ten-HP prefab variant.");
            }
            finally{UnityEngine.Object.DestroyImmediate(copy);}
            var captain=AssetDatabase.LoadAssetAtPath<GameObject>(Variant);
            wave.FindPropertyRelative("enemyPrefab").objectReferenceValue=captain;gauntletSO.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(gauntlet);
            var rest=(GameObject)PrefabUtility.InstantiatePrefab(beaconPrefab,arena);rest.name="First Stack rest before duel";rest.transform.position=new Vector3(-57.4f,2.35f,0);
            var checkpoint=rest.GetComponent<Checkpoint>();var settingsRest=new SerializedObject(checkpoint);
            var anchor=new GameObject("Safe standing anchor");anchor.transform.SetParent(rest.transform,false);anchor.transform.position=new Vector3(-57.4f,2.74f,0);
            settingsRest.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settingsRest.FindProperty("restoreHealthOnActivate").boolValue=true;
            settingsRest.FindProperty("fixedRespawnAnchor").objectReferenceValue=anchor.transform;settingsRest.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(checkpoint);
            if(!CheckpointBeaconVisual.ConfigureEditorPreview(checkpoint,art,font,outline))throw new InvalidOperationException("Rest preview could not be configured.");
            foreach(string n in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName}){var c=rest.transform.Find(n);if(c!=null)foreach(var component in c.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);}
            var sign=new GameObject("First Stack recovery tutorial");sign.transform.position=new Vector3(-57.4f,5.35f,0);var label=sign.AddComponent<TextMeshPro>();label.font=font;label.fontSharedMaterial=outline;label.alignment=TextAlignmentOptions.Center;label.fontSize=3;label.rectTransform.sizeDelta=new Vector2(12,3);
            label.text="<color=#F3C77A><b>WATCH THE CAPTAIN</b></color>\n<size=80%>Wait for OPEN, then strike.</size>";label.GetComponent<MeshRenderer>().sortingLayerName="Foreground";label.GetComponent<MeshRenderer>().sortingOrder=14;
            EditorSceneManager.MarkSceneDirty(arena);if(!EditorSceneManager.SaveScene(arena))throw new IOException("Could not save First Stack combat pacing.");
            Debug.Log("FIRST STACK PACING AUTHORED: independent 10-HP two-phase captain, genuine open contact-safe recovery, slower committed charge, explicit live cues and rest outside arena="+limit);

            var opening=EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity",OpenSceneMode.Single);var recruit=All<EnemyBase>(opening).Single(e=>e.name=="Recruit pancake");
            Physics2D.SyncTransforms();var newFloor=Physics2D.Raycast(new Vector2(-64.2f,4.8f),Vector2.down,4,LayerMask.GetMask("Ground"));
            if(recruit.hp!=1||recruit.gameObject.activeSelf||Vector2.Distance(recruit.transform.position,new Vector2(-66.5f,3))>.07f||newFloor.collider==null||Mathf.Abs(newFloor.point.y-1)>.1f)throw new InvalidOperationException("Expected old dormant one-HP recruit and clear flat floor.");
            Undo.RecordObject(recruit.transform,"Give the first jump a readable sword reaction window");recruit.transform.position=new Vector3(-64.2f,3,0);PrefabUtility.RecordPrefabInstancePropertyModifications(recruit.transform);
            EditorSceneManager.MarkSceneDirty(opening);if(!EditorSceneManager.SaveScene(opening))throw new IOException("Could not save recruit pacing.");
            if(!File.ReadAllBytes(Source).SequenceEqual(File.ReadAllBytes(Path.Combine(backup,"StackWarrior.prefab"))))throw new InvalidOperationException("Shared original boss changed unexpectedly.");
            Debug.Log("INTRODUCTORY COMBAT PACING AUTHORED: same one-HP recruit moved 2.3 units farther from first spike landing; original shared boss byte-identical; no terrain or reward IDs changed. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("INTRODUCTORY COMBAT PACING FAILED: "+e+" backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static void StepPhase(SerializedProperty phase,string title,float hp,Color tint,(BossBase.BossBehaviorState,float)[] steps)
    {
        phase.FindPropertyRelative("phaseName").stringValue=title;phase.FindPropertyRelative("enterAtHealthPercent").floatValue=hp;phase.FindPropertyRelative("phaseTint").colorValue=tint;
        phase.FindPropertyRelative("selectionMode").enumValueIndex=0;var loop=phase.FindPropertyRelative("behaviorLoop");loop.arraySize=steps.Length;
        for(int i=0;i<steps.Length;i++){var item=loop.GetArrayElementAtIndex(i);item.FindPropertyRelative("state").enumValueIndex=(int)steps[i].Item1;item.FindPropertyRelative("duration").floatValue=steps[i].Item2;item.FindPropertyRelative("facePlayerOnEnter").boolValue=steps[i].Item1!=BossBase.BossBehaviorState.Recovery;item.FindPropertyRelative("animatorTrigger").stringValue="";}
    }
}
#endif

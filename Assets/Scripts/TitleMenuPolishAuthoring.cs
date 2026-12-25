#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Original title typography and readable buttons over the existing
/// user artwork. Existing button identities, onClick events, selection and
/// save slot interfaces remain unchanged.</summary>
public static class TitleMenuPolishAuthoring
{
    const string TitleScene = "Assets/MainMenu.unity";
    static readonly Color Cream=new Color(.97f,.90f,.72f,1);
    static readonly Color Gold=new Color(.87f,.64f,.29f,1);
    static readonly Color Ink=new Color(.025f,.037f,.050f,.94f);
    [MenuItem("Tools/Adventure QA/Polish Campaign Title Presentation")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string previous=SceneManager.GetActiveScene().path;
        var scene=EditorSceneManager.OpenScene(TitleScene,OpenSceneMode.Single);
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Polish original campaign title presentation");
        bool saved=false;
        try
        {
            var canvas=scene.GetRootGameObjects().Single(g=>g.name=="Canvas").GetComponent<Canvas>();
            var play=canvas.transform.Find("PlayButton").GetComponent<Button>();
            var quit=canvas.transform.Find("QuitButton").GetComponent<Button>();
            var art=canvas.transform.Find("Background").GetComponent<Image>();
            if(play.onClick.GetPersistentEventCount()!=1||play.onClick.GetPersistentMethodName(0)!="PlayGame"||
               quit.onClick.GetPersistentEventCount()!=1||quit.onClick.GetPersistentMethodName(0)!="QuitGame"||
               art.sprite==null||canvas.transform.Find("Campaign title frame")!=null)
                throw new InvalidOperationException("Unexpected title scene controls or art.");
            string backup=Path.Combine("Backups","TitlePresentation-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
            File.Copy(TitleScene,Path.Combine(backup,"MainMenu.unity"),false);
            var font=play.GetComponentInChildren<TextMeshProUGUI>(true).font;
            if(font==null)throw new InvalidOperationException("Original title font missing.");
            Undo.RecordObject(art,"Present original artwork with calmer values");
            art.color=new Color(.78f,.77f,.75f,1);
            var frame=ImageBox(canvas.transform,"Campaign title frame",new Vector2(0,30),new Vector2(850,680),new Color(.012f,.019f,.029f,.84f));
            frame.transform.SetSiblingIndex(art.transform.GetSiblingIndex()+1);
            ImageBox(frame.transform,"Upper gold rule",new Vector2(0,303),new Vector2(702,3),Gold);
            ImageBox(frame.transform,"Lower gold rule",new Vector2(0,-301),new Vector2(702,3),new Color(.67f,.45f,.18f,.75f));
            Text(frame.transform,font,"Small campaign kicker","THE KINGDOMS AT WAR",new Vector2(0,250),new Vector2(720,48),24,Gold,FontStyles.Bold,4);
            Text(frame.transform,font,"Campaign title","BREAKFAST WAR",new Vector2(0,172),new Vector2(790,104),75,Cream,FontStyles.Bold,2);
            Text(frame.transform,font,"Campaign subtitle","A CONFECTION CRUSADE",new Vector2(0,93),new Vector2(720,55),29,Gold,FontStyles.Normal,4);
            ImageBox(frame.transform,"Title separator",new Vector2(0,49),new Vector2(500,2),new Color(.7f,.53f,.28f,.8f));
            Text(frame.transform,font,"Campaign menu hint","CHOOSE A GAME  •  EXPLORE AT YOUR OWN PACE",new Vector2(0,-250),new Vector2(770,44),18,new Color(.76f,.76f,.72f,1),FontStyles.Normal,1);
            StyleButton(play,"Play Game",new Vector2(0,-17),new Vector2(530,86),font,true);
            StyleButton(quit,"Quit",new Vector2(0,-127),new Vector2(530,75),font,false);
            // Keep deterministic controller movement as well as mouse clicks.
            Undo.RecordObject(play,"Explicit title menu navigation");
            Undo.RecordObject(quit,"Explicit title menu navigation");
            var pn=play.navigation; pn.mode=Navigation.Mode.Explicit;pn.selectOnUp=play;pn.selectOnDown=quit;pn.selectOnLeft=play;pn.selectOnRight=play;play.navigation=pn;
            var qn=quit.navigation;qn.mode=Navigation.Mode.Explicit;qn.selectOnUp=play;qn.selectOnDown=quit;qn.selectOnLeft=quit;qn.selectOnRight=quit;quit.navigation=qn;
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Title scene save failed.");
            saved=true;Undo.CollapseUndoOperations(undo);
            Debug.Log("CAMPAIGN TITLE PRESENTATION PASSED: preserved original art, actual button events and save menu; new readable title frame. Backup "+backup);
        }
        catch(Exception e){if(!saved)Undo.RevertAllDownToGroup(undo);Debug.LogError("CAMPAIGN TITLE PRESENTATION FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(previous)&&SceneManager.GetActiveScene().path!=previous&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
    [MenuItem("Tools/Adventure QA/Polish Title Button Labels")]
    static void CorrectLegacyLabels()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=TitleScene)scene=EditorSceneManager.OpenScene(TitleScene,OpenSceneMode.Single);
        var canvas=scene.GetRootGameObjects().Single(g=>g.name=="Canvas");
        if(canvas.transform.Find("Campaign title frame")==null){Debug.LogError("No polished title frame.");return;}
        string backup=Path.Combine("Backups","TitleLabelCleanup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(TitleScene,Path.Combine(backup,"MainMenu.unity"),false);
        foreach(string n in new[]{"PlayButton","QuitButton"})
        {
            var label=canvas.transform.Find(n).GetComponentInChildren<TextMeshProUGUI>(true);
            Undo.RecordObject(label,"Clear old red gradient and giant bottom margin");
            label.enableVertexGradient=false;label.margin=Vector4.zero;label.fontSharedMaterial=label.font.material;label.color=Cream;label.ForceMeshUpdate();
        }
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("TITLE BUTTON LABEL CLEANUP PASSED: legacy red gradient and 62px margin cleared. Backup "+backup);
    }
    static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size)
    {
        var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));Undo.RegisterCreatedObjectUndo(obj,"Add original title layout");
        obj.layer=parent.gameObject.layer;var rt=obj.GetComponent<RectTransform>();rt.SetParent(parent,false);
        rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=pos;rt.sizeDelta=size;
        return rt;
    }
    static Image ImageBox(Transform parent,string name,Vector2 pos,Vector2 size,Color color)
    {
        var rt=Rect(parent,name,pos,size);var img=Undo.AddComponent<Image>(rt.gameObject);img.color=color;img.raycastTarget=false;return img;
    }
    static TextMeshProUGUI Text(Transform parent,TMP_FontAsset font,string name,string contents,Vector2 pos,Vector2 size,float fontSize,Color color,FontStyles style,float spacing)
    {
        var rt=Rect(parent,name,pos,size);var text=Undo.AddComponent<TextMeshProUGUI>(rt.gameObject);
        text.font=font;text.text=contents;text.fontSize=fontSize;text.color=color;text.fontStyle=style;text.characterSpacing=spacing;
        text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;text.enableWordWrapping=false;
        return text;
    }
    static void StyleButton(Button button,string label,Vector2 pos,Vector2 size,TMP_FontAsset font,bool primary)
    {
        var rt=button.GetComponent<RectTransform>();var img=button.GetComponent<Image>();var text=button.GetComponentInChildren<TextMeshProUGUI>(true);
        Undo.RecordObject(rt,"Compact readable title button");Undo.RecordObject(img,"Warm title button border");
        Undo.RecordObject(button,"Readable button states");Undo.RecordObject(text,"Cream title button label");
        rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=pos;rt.sizeDelta=size;
        // Button's actual target graphic remains in place. Non-raycasting
        // inset and rules are visual only; existing event wiring is retained.
        img.color=Color.white;var colors=button.colors;colors.normalColor=primary?new Color(.22f,.12f,.07f,.96f):new Color(.06f,.077f,.09f,.96f);
        colors.highlightedColor=new Color(.33f,.20f,.09f,1);colors.selectedColor=new Color(.37f,.22f,.095f,1);
        colors.pressedColor=new Color(.20f,.09f,.035f,1);colors.disabledColor=new Color(.08f,.08f,.08f,.75f);colors.colorMultiplier=1;colors.fadeDuration=.1f;button.colors=colors;
        ImageBox(rt,"Top gold border",new Vector2(0,size.y*.5f-2),new Vector2(size.x,4),Gold);
        ImageBox(rt,"Bottom gold border",new Vector2(0,-size.y*.5f+2),new Vector2(size.x,4),Gold);
        ImageBox(rt,"Left gold border",new Vector2(-size.x*.5f+2,0),new Vector2(4,size.y-8),Gold);
        ImageBox(rt,"Right gold border",new Vector2(size.x*.5f-2,0),new Vector2(4,size.y-8),Gold);
        var tr=text.rectTransform;Undo.RecordObject(tr,"Fit legacy label to button");tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=new Vector2(12,3);tr.offsetMax=new Vector2(-12,-3);
        text.font=font;text.text=label;text.fontSize=primary?42:35;text.fontStyle=FontStyles.Bold;text.color=Cream;text.alignment=TextAlignmentOptions.Center;
        text.characterSpacing=1.4f;text.raycastTarget=false;text.enableAutoSizing=false;text.enableWordWrapping=false;
        text.enableVertexGradient=false;text.margin=Vector4.zero;text.fontSharedMaterial=font.material;
        text.transform.SetAsLastSibling();
    }
}
#endif

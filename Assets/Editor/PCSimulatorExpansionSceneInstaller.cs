#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates a separate playable ExpansionLab scene from primitives and wires the included systems.
/// Run from Tools > PC Simulator > Create Expansion Lab Scene.
/// </summary>
public static class PCSimulatorExpansionSceneInstaller
{
    [MenuItem("Tools/PC Simulator/Create Expansion Lab Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "ExpansionLab";
        RenderSettings.ambientLight = new Color(.55f, .55f, .55f);
        GameObject light = new GameObject("Directional Light");
        var dl = light.AddComponent<Light>(); dl.type = LightType.Directional; dl.intensity = 1.1f;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        MakeCube("Floor", new Vector3(0,-.25f,0), new Vector3(22,.5f,22), new Color(.28f,.3f,.32f));
        MakeCube("Back Wall", new Vector3(0,2.5f,10.8f), new Vector3(22,5,.4f), new Color(.48f,.49f,.5f));
        MakeCube("Left Wall", new Vector3(-10.8f,2.5f,0), new Vector3(.4f,5,22), new Color(.48f,.49f,.5f));
        MakeCube("Right Wall", new Vector3(10.8f,2.5f,0), new Vector3(.4f,5,22), new Color(.48f,.49f,.5f));

        GameObject player = new GameObject("Expansion Lab Player");
        player.transform.position = new Vector3(0,0, -7);
        var cc = player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.35f; cc.center=new Vector3(0,.9f,0);
        var view = new GameObject("View").transform; view.SetParent(player.transform); view.localPosition=new Vector3(0,1.55f,0);
        var camObj = new GameObject("Main Camera"); camObj.tag="MainCamera"; camObj.transform.SetParent(view); camObj.transform.localPosition=Vector3.zero;
        camObj.AddComponent<Camera>(); camObj.AddComponent<AudioListener>();
        var demo = player.AddComponent<ExpansionDemoController>();
        Set(demo,"view",view);

        // Garage bay and sliding door
        MakeCube("Garage Frame Left",new Vector3(-4,1.8f,8.8f),new Vector3(.25f,3.6f,.4f),Color.gray);
        MakeCube("Garage Frame Right",new Vector3(4,1.8f,8.8f),new Vector3(.25f,3.6f,.4f),Color.gray);
        GameObject door=MakeCube("Animated Garage Door",new Vector3(0,1.8f,8.65f),new Vector3(7.7f,3.4f,.25f),new Color(.75f,.78f,.8f));
        var doorCtrl=door.AddComponent<GarageDoorController>(); Set(doorCtrl,"door",door.transform); Set(doorCtrl,"openLocalOffset",new Vector3(0,3.8f,0));

        // Laptop + generator charging station
        GameObject desk=MakeCube("Desk",new Vector3(-5,.9f,1),new Vector3(4,.25f,2),new Color(.35f,.22f,.13f));
        GameObject laptop=MakeCube("Laptop",new Vector3(-5,1.12f,1),new Vector3(1.5f,.12f,1),new Color(.12f,.13f,.15f));
        var battery=laptop.AddComponent<LaptopBattery>();
        GameObject gen=MakeCube("Generator",new Vector3(-7,.65f,4),new Vector3(1.5f,1.3f,1.2f),new Color(.2f,.3f,.22f));
        var genCol=gen.GetComponent<BoxCollider>(); genCol.isTrigger=true; genCol.size=new Vector3(5,3,8);
        gen.AddComponent<GeneratorLaptopCharger>();

        // Cat
        GameObject cat=GameObject.CreatePrimitive(PrimitiveType.Sphere); cat.name="Wandering Cat"; cat.transform.position=new Vector3(3,.35f,1); cat.transform.localScale=new Vector3(.65f,.45f,.9f);
        cat.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.75f,.55f,.35f)); cat.AddComponent<CatWander>();

        // PC monitor and phone
        MakeCube("PC Tower",new Vector3(5,.85f,1),new Vector3(.8f,1.6f,.9f),new Color(.12f,.14f,.17f));
        GameObject monitor=MakeCube("New Monitor",new Vector3(5,2.1f,1.3f),new Vector3(2.4f,1.5f,.15f),new Color(.04f,.05f,.06f));
        MakeCube("Monitor Screen",new Vector3(5,2.1f,1.205f),new Vector3(2.2f,1.3f,.02f),new Color(.08f,.32f,.48f));
        MakeCube("Phone",new Vector3(0,.18f,1),new Vector3(.45f,.08f,.85f),new Color(.06f,.06f,.07f));

        // A hidden one-time collectible tucked behind the desk.
        GameObject secret=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        secret.name="Hidden Collectible - Secret Chip";
        secret.transform.position=new Vector3(-7.2f,.45f,-.1f);
        secret.transform.localScale=Vector3.one*.28f;
        secret.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.1f,.9f,.8f));
        secret.GetComponent<Collider>().isTrigger=true;
        secret.AddComponent<HiddenCollectible>();

        // Canvas and controls
        GameObject canvasObj=new GameObject("Expansion Controls",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        Canvas canvas=canvasObj.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvasObj.GetComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        if (Object.FindObjectOfType<EventSystem>()==null) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        Text status=MakeText(canvas.transform,"Expansion Lab | WASD move • Mouse look • ESC unlock cursor",new Vector2(0,-22),new Vector2(900,40),18);
        status.alignment=TextAnchor.MiddleCenter;
        MakeButton(canvas.transform,"Open / Close Garage",new Vector2(-330,70),doorCtrl,"Toggle");
        GameObject permissionObj=new GameObject("Device Permissions");
        var bridge=permissionObj.AddComponent<DevicePermissionBridge>();
        var cameraFeed=permissionObj.AddComponent<PhysicalCameraFeed>();
        var rawObj=new GameObject("Camera Preview",typeof(RectTransform),typeof(RawImage));
        rawObj.transform.SetParent(canvas.transform,false);
        var raw=rawObj.GetComponent<RectTransform>(); raw.anchorMin=new Vector2(1,1); raw.anchorMax=new Vector2(1,1); raw.pivot=new Vector2(1,1); raw.anchoredPosition=new Vector2(-20,-20); raw.sizeDelta=new Vector2(240,140);
        Set(cameraFeed,"output",rawObj.GetComponent<RawImage>()); Set(cameraFeed,"permissions",bridge);
        var perm=permissionObj.AddComponent<PermissionDemoActions>(); Set(perm,"permissions",bridge); Set(perm,"status",status);
        MakeButton(canvas.transform,"Ask Microphone",new Vector2(-330,-30),perm,"AskForMicrophone");
        MakeButton(canvas.transform,"Start Camera",new Vector2(-330,-80),cameraFeed,"StartCamera");

        GameObject musicObj=new GameObject("Music Player"); var audio=musicObj.AddComponent<AudioSource>(); var music=musicObj.AddComponent<LocalMusicPlayer>();
        MakeButton(canvas.transform,"Choose MP3",new Vector2(-330,-130),music,"PickAndPlay");
        var walletObj=new GameObject("Credits Wallet"); var wallet=walletObj.AddComponent<CreditsWallet>();
        Text walletText=MakeText(canvas.transform,"",new Vector2(330,70),new Vector2(260,40),22);
        Set(wallet,"balanceLabel",walletText);

        EditorSceneManager.MarkSceneDirty(scene);
        string path="Assets/Scenes/ExpansionLab.unity";
        EditorSceneManager.SaveScene(scene,path);
        var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        string sceneAssetPath = path;
        if (!buildScenes.Exists(x => x.path == sceneAssetPath))
            buildScenes.Add(new EditorBuildSettingsScene(sceneAssetPath, true));
        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("PC Simulator Expansion","ExpansionLab scene created. Open Assets/Scenes/ExpansionLab.unity and press Play.","OK");
    }

    private static GameObject MakeCube(string name,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.position=pos; go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=Mat(color); return go;
    }
    private static Material Mat(Color c)
    {
        Shader shader=Shader.Find("Standard"); if(shader==null) shader=Shader.Find("Universal Render Pipeline/Lit");
        Material m=new Material(shader); m.color=c; return m;
    }
    private static Text MakeText(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize)
    {
        GameObject go=new GameObject("Text - "+value,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)); go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f); rt.anchoredPosition=pos; rt.sizeDelta=size;
        Text t=go.GetComponent<Text>(); t.text=value; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=fontSize; t.color=Color.white; t.alignment=TextAnchor.MiddleLeft; return t;
    }
    private static void MakeButton(Transform parent,string label,Vector2 pos,Object target,string method, params object[] args)
    {
        GameObject go=new GameObject("Button - "+label,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button)); go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f); rt.anchoredPosition=pos; rt.sizeDelta=new Vector2(230,42);
        go.GetComponent<Image>().color=new Color(.12f,.35f,.55f,.95f);
        Button b=go.GetComponent<Button>();
        Text text=MakeText(go.transform,label,Vector2.zero,new Vector2(220,38),15); text.alignment=TextAnchor.MiddleCenter;
        if(target!=null)
        {
            // Use strongly typed persistent listeners for supported methods.
            if(target is GarageDoorController gd && method=="Toggle") UnityEventTools.AddPersistentListener(b.onClick,gd.Toggle);
            else if(target is LaptopBattery lb && method=="ChargeFromGenerator") UnityEventTools.AddPersistentListener(b.onClick,()=>lb.ChargeFromGenerator((float)args[0]));
            else if(target is PermissionDemoActions pd && method=="AskForMicrophone") UnityEventTools.AddPersistentListener(b.onClick,pd.AskForMicrophone);
            else if(target is PhysicalCameraFeed cf && method=="StartCamera") UnityEventTools.AddPersistentListener(b.onClick,cf.StartCamera);
            else if(target is LocalMusicPlayer mp && method=="PickAndPlay") UnityEventTools.AddPersistentListener(b.onClick,mp.PickAndPlay);
        }
    }
    private static void Set(Object component,string field,object value)
    {
        var so=new SerializedObject(component); var p=so.FindProperty(field); if(p==null)return;
        if(value is Object o) p.objectReferenceValue=o;
        else if(value is Vector3 v) p.vector3Value=v;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif

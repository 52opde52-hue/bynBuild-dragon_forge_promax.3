
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ForgeGame : MonoBehaviour
{
    CharacterController player;
    Camera cam;
    Transform dragon;
    Text hud, hint;
    Button actionButton;
    int contract=1, days=5, target=70, paid=0, value=0, strikes=0, relicCoins=4860;
    bool hasSword=false, relicPanel=false, gameStarted=false;
    float swing=0, messageTime=0;
    string message="اقترب من الفرن واسحب سيفًا";
    Transform sword;
    readonly Dictionary<string, Vector3> stations = new Dictionary<string, Vector3>();
    Material MakeMat(Color c, float emission=0) {
        var m=new Material(Shader.Find("Standard")); m.color=c;
        if(emission>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*emission);}
        return m;
    }
    GameObject Cube(string n, Vector3 p, Vector3 s, Color c, Transform parent=null, float emission=0) {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=n;o.transform.position=p;o.transform.localScale=s;
        if(parent)o.transform.SetParent(parent,true);
        o.GetComponent<Renderer>().material=MakeMat(c,emission);return o;
    }
    GameObject Sphere(string n, Vector3 p, Vector3 s, Color c, Transform parent=null, float emission=0) {
        var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name=n;o.transform.position=p;o.transform.localScale=s;
        if(parent)o.transform.SetParent(parent,true);o.GetComponent<Renderer>().material=MakeMat(c,emission);return o;
    }
    void Start(){
        BuildWorld(); BuildPlayer(); BuildUI(); UpdateHud();
    }
    void BuildWorld(){
        RenderSettings.ambientLight=new Color(.18f,.16f,.19f);
        RenderSettings.fog=true;RenderSettings.fogColor=new Color(.045f,.04f,.05f);RenderSettings.fogDensity=.025f;
        var light=new GameObject("Warm forge lighting").AddComponent<Light>();light.type=LightType.Directional;light.color=new Color(1f,.62f,.35f);light.intensity=1.15f;light.transform.rotation=Quaternion.Euler(42,-32,0);
        Cube("Stone floor",new Vector3(0,-.25f,3),new Vector3(22,.5f,22),new Color(.22f,.2f,.22f));
        for(int i=0;i<11;i++){
            Cube("Back stone wall",new Vector3(-10+i*2,2.5f,13),new Vector3(1.95f,5,.6f),new Color(.28f,.24f,.25f));
            Cube("Front stone wall",new Vector3(-10+i*2,2.5f,-7),new Vector3(1.95f,5,.6f),new Color(.25f,.22f,.24f));
        }
        for(int j=0;j<10;j++){
            Cube("Left stone wall",new Vector3(-11,2.5f,-6+j*2),new Vector3(.6f,5,1.95f),new Color(.28f,.24f,.25f));
            Cube("Right stone wall",new Vector3(11,2.5f,-6+j*2),new Vector3(.6f,5,1.95f),new Color(.25f,.22f,.24f));
        }
        // Fireplace
        Cube("Forge brickwork",new Vector3(-7,1.2f,9),new Vector3(3,2.4f,2),new Color(.24f,.2f,.2f));
        Sphere("Forge fire",new Vector3(-7,1.1f,7.95f),new Vector3(1.5f,1.1f,.25f),new Color(1,.25f,.025f),null,2.8f);
        var fireLight=new GameObject("Fire point light").AddComponent<Light>();fireLight.type=LightType.Point;fireLight.range=9;fireLight.intensity=5;fireLight.color=new Color(1,.28f,.06f);fireLight.transform.position=new Vector3(-7,2,8);
        // Anvil
        Cube("Anvil base",new Vector3(0,.45f,4.5f),new Vector3(1.1f,.8f,.9f),new Color(.19f,.2f,.24f));
        Cube("Anvil top",new Vector3(0,1.05f,4.5f),new Vector3(1.9f,.35f,.75f),new Color(.38f,.4f,.46f));
        // Dragon
        dragon=new GameObject("Ancient dragon").transform;dragon.position=new Vector3(0,1.2f,10.4f);
        Sphere("Dragon torso",dragon.position,new Vector3(2.5f,1.6f,3f),new Color(.22f,.045f,.055f),dragon);
        Sphere("Dragon head",dragon.position+new Vector3(0,.6f,-1.55f),new Vector3(1.15f,1f,1.15f),new Color(.32f,.06f,.065f),dragon);
        for(int side=-1;side<=1;side+=2){
            Sphere("Dragon eye",dragon.position+new Vector3(side*.42f,.85f,-2.05f),new Vector3(.16f,.16f,.12f),Color.yellow,dragon,1.5f);
            var wing=Cube("Dragon wing",dragon.position+new Vector3(side*1.55f,1.2f,.1f),new Vector3(2.8f,.12f,2.4f),new Color(.12f,.035f,.05f),dragon);
            wing.transform.localRotation=Quaternion.Euler(0,0,side*24);
            var horn=Cube("Dragon horn",dragon.position+new Vector3(side*.45f,1.25f,-1.8f),new Vector3(.16f,.7f,.16f),new Color(.65f,.58f,.42f),dragon);horn.transform.localRotation=Quaternion.Euler(0,0,side*20);
        }
        // Tribute chest and relic machine
        Cube("Tribute chest",new Vector3(0,.55f,7.6f),new Vector3(2,.9f,1.2f),new Color(.35f,.19f,.07f));
        Cube("Chest gold band",new Vector3(0,.6f,6.98f),new Vector3(.2f,1,.08f),new Color(.9f,.62f,.13f),null,1);
        Cube("Relic machine",new Vector3(7,1.3f,9),new Vector3(2,2.6f,1.6f),new Color(.16f,.13f,.27f));
        Sphere("Relic orb",new Vector3(7,2.1f,8.12f),new Vector3(.85f,.85f,.25f),new Color(.15f,.8f,1),null,2);
        stations["الفرن"]=new Vector3(-7,0,9);stations["السندان"]=new Vector3(0,0,4.5f);stations["الجزية"]=new Vector3(0,0,7.6f);stations["الآثار"]=new Vector3(7,0,9);
        for(int x=-8;x<=8;x+=16)for(int z=-3;z<=3;z+=6){Cube("Stone pillar",new Vector3(x,2.5f,z),Vector3.one,new Color(.3f,.28f,.3f));}
        for(int i=0;i<8;i++){var t=Sphere("Floating ember",new Vector3(Random.Range(-8,8),Random.Range(.5f,3),Random.Range(1,11)),Vector3.one*.08f,new Color(1,.35f,.04f),null,1.8f);Destroy(t,Random.Range(3,8));}
    }
    void BuildPlayer(){
        var go=new GameObject("Player");go.transform.position=new Vector3(0,0,0);
        player=go.AddComponent<CharacterController>();player.height=1.8f;player.radius=.35f;
        cam=new GameObject("First person camera").AddComponent<Camera>();cam.transform.SetParent(go.transform);cam.transform.localPosition=new Vector3(0,1.62f,0);cam.fieldOfView=76;
        Cursor.lockState=CursorLockMode.Locked;
    }
    void BuildUI(){
        var canvas=new GameObject("HUD").AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;canvas.gameObject.AddComponent<GraphicRaycaster>();
        hud=MakeText(canvas.transform,"HUD Text",new Vector2(0,1),new Vector2(0,1),new Vector2(20,-18),new Vector2(650,100),22,TextAnchor.UpperLeft);
        hint=MakeText(canvas.transform,"Hint",new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,25),new Vector2(800,70),22,TextAnchor.MiddleCenter);
        var bgo=new GameObject("Action button");bgo.transform.SetParent(canvas.transform,false);var img=bgo.AddComponent<Image>();img.color=new Color(.65f,.32f,.08f,.85f);
        var rt=bgo.GetComponent<RectTransform>();rt.anchorMin=new Vector2(1,0);rt.anchorMax=new Vector2(1,0);rt.pivot=new Vector2(1,0);rt.anchoredPosition=new Vector2(-35,35);rt.sizeDelta=new Vector2(145,90);
        actionButton=bgo.AddComponent<Button>();actionButton.onClick.AddListener(Act);
        var tx=MakeText(bgo.transform,"Action label",new Vector2(0,0),new Vector2(1,1),Vector2.zero,new Vector2(0,0),20,TextAnchor.MiddleCenter);tx.text="تفاعل";
        MakeText(canvas.transform,"Controls",new Vector2(0,0),new Vector2(0,0),new Vector2(20,20),new Vector2(450,45),16,TextAnchor.LowerLeft).text="WASD حركة  •  Mouse نظر  •  E تفاعل";
    }
    Text MakeText(Transform p,string n,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,int fs,TextAnchor align){
        var o=new GameObject(n);o.transform.SetParent(p,false);var t=o.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=fs;t.color=Color.white;t.alignment=align;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;
        var r=o.GetComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.pivot=new Vector2(amin.x,amin.y);r.anchoredPosition=pos;r.sizeDelta=size;return t;
    }
    void Update(){
        if(!gameStarted)return;
        float mx=Input.GetAxis("Mouse X"),my=Input.GetAxis("Mouse Y");
        player.transform.Rotate(0,mx*2.2f,0);cam.transform.localRotation=Quaternion.Euler(Mathf.Clamp(cam.transform.localEulerAngles.x-my*2.2f,-65,65),0,0);
        Vector3 move=(player.transform.forward*Input.GetAxisRaw("Vertical")+player.transform.right*Input.GetAxisRaw("Horizontal")).normalized;
        player.SimpleMove(move*4.2f);
        if(Input.GetKeyDown(KeyCode.E))Act();
        if(Input.GetKeyDown(KeyCode.Escape))Cursor.lockState=CursorLockMode.None;
        if(swing>0)swing-=Time.deltaTime;
        dragon.localPosition=new Vector3(0,1.2f+Mathf.Sin(Time.time*1.4f)*.08f,10.4f);
        if(messageTime>0){messageTime-=Time.deltaTime;hint.text=message;}else hint.text=Nearby();
        if(Input.GetMouseButtonDown(0)&&hasSword&&Vector3.Distance(player.transform.position,stations["السندان"])<3.4f)Strike();
        UpdateHud();
    }
    string Nearby(){
        string best="";float d=3.2f;
        foreach(var s in stations){float q=Vector3.Distance(player.transform.position,s.Value);if(q<d){d=q;best=s.Key;}}
        return best==""?"استكشف الورشة":"اضغط E للتفاعل مع "+best;
    }
    void Say(string s){message=s;messageTime=2.5f;}
    void Act(){
        string n=Nearby();
        if(n.Contains("الفرن")){
            if(hasSword)Say("معك سيف بالفعل");else if(days<=0)Say("انتهت الأيام");else{hasSword=true;value=10;strikes=0;days--;SpawnSword();Say("سيف جديد — اذهب إلى السندان");}
        }else if(n.Contains("السندان")){if(!hasSword)Say("اسحب سيفًا من الفرن أولًا");else Strike();}
        else if(n.Contains("الجزية")){if(!hasSword)Say("لا يوجد سيف لتقديمه");else{paid+=value;hasSword=false;if(sword)Destroy(sword.gameObject);Say("قُدّمت الجزية بقيمة "+value);Resolve();}}
        else if(n.Contains("الآثار")){if(!hasSword)Say("اسحب سيفًا أولًا لفتح آلة الآثار");else{relicCoins+=value;hasSword=false;if(sword)Destroy(sword.gameObject);Say("الآلة استهلكت السيف ومنحتك "+value+" رصيدًا");}}
        else Say("اقترب من إحدى المحطات");
    }
    void SpawnSword(){
        if(sword)Destroy(sword.gameObject);
        sword=new GameObject("Forged sword").transform;sword.SetParent(cam.transform);sword.localPosition=new Vector3(.42f,-.35f,.75f);sword.localRotation=Quaternion.Euler(8,0,-25);
        var blade=Cube("Hot steel blade",Vector3.zero,new Vector3(.09f,.85f,.035f),new Color(.75f,.8f,.9f),sword,.3f);blade.transform.localPosition=new Vector3(0,.45f,0);
        var h=Cube("Sword handle",Vector3.zero,new Vector3(.12f,.28f,.12f),new Color(.32f,.16f,.07f),sword);h.transform.localPosition=new Vector3(0,-.08f,0);
        var guard=Cube("Sword guard",Vector3.zero,new Vector3(.38f,.06f,.09f),new Color(.7f,.52f,.2f),sword);guard.transform.localPosition=new Vector3(0,.03f,0);
    }
    void Strike(){
        if(!hasSword)return;
        strikes++;swing=.35f;
        if(Random.value<Mathf.Clamp(.04f+.035f*(strikes-1),.02f,.85f)){hasSword=false;if(sword)Destroy(sword.gameObject);Say("تحطّم السيف! اسحب سيفًا جديدًا");Resolve();return;}
        int gain=Random.Range(5,13);if(Random.value<.1f)gain*=2;value+=gain;Say("ضربة ناجحة! +"+gain);
        if(sword){sword.localRotation=Quaternion.Euler(-35,0,35);Invoke(nameof(ResetSword),.18f);}
    }
    void ResetSword(){if(sword)sword.localRotation=Quaternion.Euler(8,0,-25);}
    void Resolve(){if(paid>=target){contract++;target+=60;paid=0;days=5;Say("اكتمل العقد! العقد التالي أصعب");}else if(days<=0&&!hasSword)Say("انتهت أيام العقد — حاول مجددًا");}
    void UpdateHud(){if(hud)hud.text=$"العقد {contract}    الأيام {days}    الجزية {paid}/{target}\\nالسيف: {(hasSword?value.ToString():"لا يوجد")}    الضربات: {strikes}    الرصيد: {relicCoins}";}
}

using UnityEngine; using UnityEngine.UI; using UnityEngine.EventSystems;
public class RuntimeGameSetup : MonoBehaviour {
    PlayerMotor motor; PlayerStats stats; CameraMode camMode; PhoneMenu phone; Text status; GameObject phonePanel; Canvas canvas;
    void Start(){ BuildWorld(); BuildUI(); ShowIntro(); }
    void BuildWorld(){
        RenderSettings.ambientLight=new Color(.62f,.65f,.72f);
        var sun=new GameObject("Sun"); var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.15f; sun.transform.rotation=Quaternion.Euler(50,-30,0);
        Make(PrimitiveType.Plane,"Земля",new Vector3(0,0,0),new Vector3(12,1,12),new Color(.22f,.38f,.28f));
        for(int i=0;i<16;i++){float x=(i%8-4)*5f,z=(i/8==0?1:7)*5f,h=4+(i*7%9);Make(PrimitiveType.Cube,"Дом",new Vector3(x,h/2,z),new Vector3(3,h,3),new Color(.34f,.39f,.48f));}
        var p=Make(PrimitiveType.Capsule,"John",new Vector3(0,1,0),Vector3.one,new Color(.18f,.35f,.78f)); p.GetComponent<CapsuleCollider>().enabled=false; motor=p.AddComponent<PlayerMotor>(); p.AddComponent<CharacterController>(); stats=p.AddComponent<PlayerStats>();
        var co=new GameObject("Main Camera"); co.tag="MainCamera"; var camera=co.AddComponent<Camera>(); co.AddComponent<AudioListener>(); camMode=co.AddComponent<CameraMode>(); camMode.player=p.transform; camMode.gameCamera=camera; motor.cameraTransform=co.transform; co.transform.position=new Vector3(0,4,-7); co.transform.LookAt(p.transform);
        gameObject.AddComponent<MissionManager>();
    }
    GameObject Make(PrimitiveType t,string n,Vector3 pos,Vector3 scale,Color c){var o=GameObject.CreatePrimitive(t);o.name=n;o.transform.position=pos;o.transform.localScale=scale;var m=new Material(Shader.Find("Standard"));m.color=c;o.GetComponent<Renderer>().material=m;return o;}
    void BuildUI(){
        var ev=FindObjectOfType<EventSystem>(); if(!ev){var e=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));}
        var go=new GameObject("MobileCanvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)); canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1080,1920);scaler.matchWidthOrHeight=.5f;
        status=Label(go.transform,"СТАТУС",new Vector2(0,1),new Vector2(0,1),new Vector2(24,-35),new Vector2(650,100),24,Color.white,"ЗДОРОВЬЕ 500/500   РОЗЫСК ☆☆☆☆☆☆☆");
        MakeHold(go.transform,"◀",new Vector2(0,0),new Vector2(0,0),new Vector2(95,115),new Vector2(145,145),HoldButton.Axis.X,-1);
        MakeHold(go.transform,"▶",new Vector2(0,0),new Vector2(0,0),new Vector2(405,115),new Vector2(145,145),HoldButton.Axis.X,1);
        MakeHold(go.transform,"▲",new Vector2(0,0),new Vector2(0,0),new Vector2(250,260),new Vector2(145,145),HoldButton.Axis.Y,1);
        MakeHold(go.transform,"▼",new Vector2(0,0),new Vector2(0,0),new Vector2(250,-25),new Vector2(145,145),HoldButton.Axis.Y,-1);
        MakeButton(go.transform,"КАМЕРА",new Vector2(1,1),new Vector2(1,1),new Vector2(-150,-70),new Vector2(230,90),()=>camMode.ToggleCamera());
        MakeButton(go.transform,"ТЕЛЕФОН",new Vector2(1,1),new Vector2(1,1),new Vector2(-150,-175),new Vector2(230,90),()=>phone.TogglePhone());
        MakeButton(go.transform,"+ РОЗЫСК",new Vector2(1,0),new Vector2(1,0),new Vector2(-150,160),new Vector2(230,90),()=>{stats.AddWantedStar();Refresh();});
        MakeButton(go.transform,"- 50 HP",new Vector2(1,0),new Vector2(1,0),new Vector2(-150,55),new Vector2(230,90),()=>{stats.Damage(50);Refresh();});
        phonePanel=Panel(go.transform,"ТЕЛЕФОН ДЖОНА",new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(650,700));
        Label(phonePanel.transform,"PHONE",new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-45),new Vector2(560,90),38,new Color(.25f,.8f,1),"ТЕЛЕФОН ДЖОНА");
        string[] tabs={"КАРТА","СООБЩЕНИЯ","ГАРАЖ","БАНК","МИССИИ"}; for(int i=0;i<tabs.Length;i++){string s=tabs[i];MakeButton(phonePanel.transform,s,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-145-i*95),new Vector2(470,75),()=>Debug.Log("Телефон: "+s));}
        MakeButton(phonePanel.transform,"ЗАКРЫТЬ",new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,55),new Vector2(300,75),()=>phone.TogglePhone());phone=new GameObject("PhoneMenu").AddComponent<PhoneMenu>();phone.phonePanel=phonePanel;phonePanel.SetActive(false);
    }
    void Refresh(){status.text="ЗДОРОВЬЕ "+stats.Health+"/500   РОЗЫСК "+new string('★',stats.WantedStars)+new string('☆',7-stats.WantedStars);}
    void ShowIntro(){var panel=Panel(canvas.transform,"INTRO",new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(900,1250)); Image bg=panel.GetComponent<Image>();bg.color=new Color(.035f,.045f,.09f,.97f);
        Label(panel.transform,"TITLE",new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-105),new Vector2(820,150),48,new Color(1,.78f,.18f),"JOHN & ALICE");
        Label(panel.transform,"SUB",new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-195),new Vector2(820,80),26,Color.white,"LIFE OF CRIME");
        string[] frames={"КАДР 1\nБольшой город. Новая жизнь.","КАДР 2\nДжон встречает Алису. Их судьбы переплетаются.","КАДР 3\nРешения меняют город. История начинается!"};
        for(int i=0;i<3;i++){var f=Panel(panel.transform,"COMIC PANEL",new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-330-i*205),new Vector2(740,170));f.GetComponent<Image>().color=new Color(.12f,.19f,.3f);Label(f.transform,"FRAME",new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(700,145),25,Color.white,frames[i]);}
        MakeButton(panel.transform,"НАЧАТЬ ИГРУ",new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,150),new Vector2(600,100),()=>Destroy(panel));
        MakeButton(panel.transform,"ПРОПУСТИТЬ",new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,45),new Vector2(600,80),()=>Destroy(panel));
    }
    GameObject Panel(Transform parent,string n,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size){var o=new GameObject(n,typeof(RectTransform),typeof(Image));o.transform.SetParent(parent,false);var r=o.GetComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size;o.GetComponent<Image>().color=new Color(.04f,.07f,.12f,.88f);return o;}
    Text Label(Transform parent,string n,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,int font,Color color,string value){var o=new GameObject(n,typeof(RectTransform),typeof(Text));o.transform.SetParent(parent,false);var r=o.GetComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size;var t=o.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=font;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.text=value;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;return t;}
    void MakeHold(Transform p,string txt,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,HoldButton.Axis axis,float val){var o=Panel(p,"Hold "+txt,amin,amax,pos,size);o.GetComponent<Image>().color=new Color(.05f,.08f,.12f,.68f);Label(o.transform,"Text",new Vector2(0,0),new Vector2(1,1),Vector2.zero,size,48,Color.white,txt);var h=o.AddComponent<HoldButton>();h.motor=motor;h.axis=axis;h.value=val;}
    void MakeButton(Transform p,string txt,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,UnityEngine.Events.UnityAction action){var o=Panel(p,"Button "+txt,amin,amax,pos,size);o.GetComponent<Image>().color=new Color(.08f,.28f,.48f,.9f);var b=o.AddComponent<Button>();b.onClick.AddListener(action);Label(o.transform,"Text",new Vector2(0,0),new Vector2(1,1),Vector2.zero,size,25,Color.white,txt);}
}

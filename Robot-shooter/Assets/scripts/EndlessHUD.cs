using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class EndlessHUD : MonoBehaviour
{
    public Font font;
    public Sprite[] menuRobotFrames;
    public Sprite menuDefeatedRobot;
    EndlessRun run;
    RectTransform safe;
    GameObject overlay, portrait, touch, footer, veil;
    Text distance, best, healthLabel, heading, body, primaryLabel, soundLabel, help, levelBannerTitle, levelBannerBody;
    Image healthFill, levelFill;
    GameObject bossPanel;
    Image bossFill;
    Text bossTitle,bossHealth;
    int displayedBossHealth=-1;
    CanvasGroup levelBanner;
    CanvasGroup menuFade;
    RectTransform menuRect;
    Image menuRobot;
    Text menuRecord;
    Text hudRecord,menuEyebrow,heroStatus;
    Button primary, pauseButton;
    EndlessRun.Phase previous = (EndlessRun.Phase)(-1);
    float deathAt;
    int displayedDistance=-1, displayedHealth=-1;
    bool displayedMute;
    bool touchDetected;
    long displayedLevel=-1, announcedLevel;
    float announcedAt;
    float menuShownAt;
    int menuFrame=-1;
    Rect lastSafe;
    readonly Color ink = new Color(0.055f,0.10f,0.13f,0.96f);
    readonly Color accent = new Color(1,0.70f,0.28f);
    readonly Color cyan = new Color(0.43f,0.88f,0.90f);
    public void Bind(EndlessRun owner)
    {
        run=owner;
        touchDetected=Application.isMobilePlatform || SystemInfo.deviceType==DeviceType.Handheld;
        var canvas=gameObject.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=100;
        var scale=gameObject.AddComponent<CanvasScaler>(); scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720); scale.matchWidthOrHeight=0.5f;
        gameObject.AddComponent<GraphicRaycaster>();
        if(!EventSystem.current) new GameObject("Event System",typeof(EventSystem),typeof(StandaloneInputModule));
        safe=Rect("Safe area",transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var bar=Panel("Status",safe,new Vector2(0,1),new Vector2(1,1),new Vector2(0,-92),Vector2.zero,ink);
        Label("Brand",bar,"ROBOT SHOOTER",19,new Vector2(129,-28),new Vector2(210,30),TextAnchor.MiddleLeft,accent);
        Panel("Status edge",bar,Vector2.zero,new Vector2(1,0),Vector2.zero,new Vector2(0,2),new Color(cyan.r,cyan.g,cyan.b,0.35f));
        healthLabel=Label("Health",bar,"HULL 100",touchDetected?18:15,new Vector2(79,-60),new Vector2(110,24),TextAnchor.MiddleLeft,Color.white);
        var track=Panel("Hull track",bar,Vector2.zero,Vector2.zero,new Vector2(130,20),new Vector2(310,31),new Color(1,1,1,0.12f));
        healthFill=Panel("Hull",track,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,cyan).GetComponent<Image>();
        for(int i=1;i<10;i++)Panel("Hull division",track,new Vector2(i/10f,0),new Vector2(i/10f,1),new Vector2(-1,0),new Vector2(1,0),ink);
        distance=Label("Level",bar,"LEVEL 1",28,new Vector2(0,-28),new Vector2(330,36),TextAnchor.MiddleCenter,Color.white);
        distance.fontStyle=FontStyle.Bold;
        distance.rectTransform.anchorMin=distance.rectTransform.anchorMax=new Vector2(0.5f,1);
        best=Label("Progress",bar,"0 / 96 m",touchDetected?16:13,new Vector2(0,-57),new Vector2(340,22),TextAnchor.MiddleCenter,new Color(0.7f,0.8f,0.81f));
        best.rectTransform.anchorMin=best.rectTransform.anchorMax=new Vector2(0.5f,1);
        var progressTrack=Panel("Level progress",bar,new Vector2(0.5f,1),new Vector2(0.5f,1),new Vector2(-155,-80),new Vector2(155,-76),new Color(1,1,1,0.12f));
        levelFill=Panel("Completed distance",progressTrack,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,cyan).GetComponent<Image>();
        hudRecord=Label("Best run",bar,"BEST 0 m",14,new Vector2(-228,-46),new Vector2(165,32),TextAnchor.MiddleRight,new Color(0.65f,0.79f,0.8f));
        hudRecord.rectTransform.anchorMin=hudRecord.rectTransform.anchorMax=new Vector2(1,1);
        var pause=MakeButton("Pause",bar,"PAUSE",new Vector2(-72,-46),new Vector2(108,46),()=>run.TogglePause());
        pauseButton=pause;
        pause.GetComponent<RectTransform>().anchorMin=pause.GetComponent<RectTransform>().anchorMax=new Vector2(1,1);
        veil=Panel("Menu shade",safe,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(0.015f,0.04f,0.06f,0.5f)).gameObject;
        overlay=Panel("Run panel",safe,new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),new Vector2(-450,-220),new Vector2(450,220),new Color(0.045f,0.10f,0.13f,0.98f)).gameObject;
        var frame=overlay.AddComponent<Outline>();frame.effectColor=new Color(cyan.r,cyan.g,cyan.b,0.28f);frame.effectDistance=new Vector2(1,-1);
        menuRect=overlay.GetComponent<RectTransform>();
        menuFade=overlay.AddComponent<CanvasGroup>();
        var op=overlay.transform;
        var showcase=Panel("Robot showcase",op,new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),new Vector2(-434,-204),new Vector2(-106,204),new Color(0.08f,0.17f,0.20f));
        Panel("Showcase rail",showcase,Vector2.zero,new Vector2(0,1),Vector2.zero,new Vector2(3,0),cyan);
        for(int i=0;i<3;i++)
        {
            var line=Panel("Showcase detail",showcase,new Vector2(0,0.5f),new Vector2(1,0.5f),new Vector2(18,i*28-56),new Vector2(-18,i*28-55),new Color(cyan.r,cyan.g,cyan.b,0.10f));
            line.localRotation=Quaternion.Euler(0,0,18);
        }
        var heroRect=Rect("Robot portrait",op,new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,Vector2.zero);
        heroRect.sizeDelta=new Vector2(270,300);heroRect.anchoredPosition=new Vector2(-275,10);
        menuRobot=heroRect.gameObject.AddComponent<Image>();menuRobot.preserveAspect=true;menuRobot.raycastTarget=false;
        if(menuRobotFrames!=null && menuRobotFrames.Length>0)menuRobot.sprite=menuRobotFrames[0];
        heroStatus=Label("Robot status",op,"SYSTEM ONLINE",touchDetected?18:13,new Vector2(-275,-42),new Vector2(300,24),TextAnchor.MiddleCenter,cyan);
        heroStatus.rectTransform.anchorMin=heroStatus.rectTransform.anchorMax=new Vector2(0.5f,1);
        menuEyebrow=Label("Frontier label",op,"THE ENDLESS FRONTIER",14,new Vector2(165,-42),new Vector2(480,24),TextAnchor.MiddleCenter,cyan);
        menuEyebrow.rectTransform.anchorMin=menuEyebrow.rectTransform.anchorMax=new Vector2(0.5f,1);
        menuRecord=Label("Record",op,"BEST LEVEL 1",19,new Vector2(-275,-382),new Vector2(300,62),TextAnchor.MiddleCenter,accent);
        menuRecord.rectTransform.anchorMin=menuRecord.rectTransform.anchorMax=new Vector2(0.5f,1);
        heading=Label("Title",op,"ROBOT SHOOTER",34,new Vector2(165,-89),new Vector2(500,48),TextAnchor.MiddleCenter,accent);
        heading.fontStyle=FontStyle.Bold;
        heading.rectTransform.anchorMin=heading.rectTransform.anchorMax=new Vector2(0.5f,1);
        body=Label("Description",op,"An endless frontier. One level at a time.",touchDetected?20:18,new Vector2(165,-172),new Vector2(475,92),TextAnchor.MiddleCenter,new Color(0.82f,0.9f,0.90f));
        body.rectTransform.anchorMin=body.rectTransform.anchorMax=new Vector2(0.5f,1);
        primary=MakeButton("Primary",op,"PLAY LEVEL 1",new Vector2(165,-276),new Vector2(330,62),Primary);
        primary.GetComponent<RectTransform>().anchorMin=primary.GetComponent<RectTransform>().anchorMax=new Vector2(0.5f,1);
        primaryLabel=primary.GetComponentInChildren<Text>();
        var sound=MakeButton("Sound",op,"SOUND ON",new Vector2(165,-357),new Vector2(190,40),()=>run.ToggleSound());
        sound.GetComponent<RectTransform>().anchorMin=sound.GetComponent<RectTransform>().anchorMax=new Vector2(0.5f,1);
        soundLabel=sound.GetComponentInChildren<Text>();
        footer=Panel("Keyboard footer",safe,Vector2.zero,new Vector2(1,0),Vector2.zero,new Vector2(0,44),ink).gameObject;
        help=Label("Controls",safe,"A / D  MOVE       SPACE  JUMP       MOUSE  FIRE       ESC  PAUSE",15,new Vector2(0,22),new Vector2(1000,30),TextAnchor.MiddleCenter,new Color(0.75f,0.85f,0.85f));
        help.rectTransform.anchorMin=help.rectTransform.anchorMax=new Vector2(0.5f,0);
        bossPanel=Panel("Boss encounter",safe,new Vector2(0.5f,0),new Vector2(0.5f,0),new Vector2(-250,58),new Vector2(250,126),ink).gameObject;
        bossTitle=Label("Boss title",bossPanel.transform,"FRONTIER BOSS",touchDetected?21:17,new Vector2(0,-18),new Vector2(460,26),TextAnchor.MiddleCenter,accent);
        bossTitle.rectTransform.anchorMin=bossTitle.rectTransform.anchorMax=new Vector2(0.5f,1);
        var bossTrack=Panel("Boss hull track",bossPanel.transform,new Vector2(0,0),new Vector2(1,0),new Vector2(20,14),new Vector2(-20,25),new Color(1,1,1,0.12f));
        bossFill=Panel("Boss hull",bossTrack,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,accent).GetComponent<Image>();
        bossHealth=Label("Boss health",bossPanel.transform,"",touchDetected?20:16,new Vector2(0,-49),new Vector2(450,24),TextAnchor.MiddleCenter,Color.white);
        bossHealth.rectTransform.anchorMin=bossHealth.rectTransform.anchorMax=new Vector2(0.5f,1);bossPanel.SetActive(false);
        touch=new GameObject("Touch controls",typeof(RectTransform));touch.transform.SetParent(safe,false);
        var tr=touch.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;
        Touch("Left","<",new Vector2(65,65),RunTouchButton.Action.Left,false);
        Touch("Right",">",new Vector2(175,65),RunTouchButton.Action.Right,false);
        Touch("Jump","JUMP",new Vector2(-190,65),RunTouchButton.Action.Jump,true);
        Touch("Fire","FIRE",new Vector2(-65,65),RunTouchButton.Action.Fire,true);
        var bannerRect=Panel("Level announcement",safe,new Vector2(0.5f,1),new Vector2(0.5f,1),new Vector2(-230,-170),new Vector2(230,-102),ink);
        Panel("Announcement edge",bannerRect,Vector2.zero,new Vector2(0,1),Vector2.zero,new Vector2(3,0),cyan);
        levelBanner=bannerRect.gameObject.AddComponent<CanvasGroup>();levelBanner.alpha=0;levelBanner.blocksRaycasts=false;
        levelBannerTitle=Label("Level title",bannerRect,"LEVEL 1",25,new Vector2(0,-23),new Vector2(480,30),TextAnchor.MiddleCenter,accent);
        levelBannerTitle.rectTransform.anchorMin=levelBannerTitle.rectTransform.anchorMax=new Vector2(0.5f,1);
        levelBannerBody=Label("Level detail",bannerRect,EndlessProgression.Region(1),15,new Vector2(0,-52),new Vector2(480,24),TextAnchor.MiddleCenter,Color.white);
        levelBannerBody.rectTransform.anchorMin=levelBannerBody.rectTransform.anchorMax=new Vector2(0.5f,1);
        portrait=Panel("Rotate device",transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,ink).gameObject;
        var msg=Label("Rotate message",portrait.transform,"ROTATE YOUR DEVICE\n\nPlay Robot Shooter in landscape.",25,Vector2.zero,new Vector2(500,200),TextAnchor.MiddleCenter,accent);
        msg.rectTransform.anchorMin=msg.rectTransform.anchorMax=new Vector2(0.5f,0.5f);
        RefreshLayout();
    }
    void Primary()
    {
        if(run.State==EndlessRun.Phase.Dead)run.Retry();
        else if(run.State==EndlessRun.Phase.Ready)run.Begin();
        else if(run.State==EndlessRun.Phase.Paused)run.TogglePause();
    }
    void Touch(string name,string label,Vector2 position,RunTouchButton.Action action,bool right)
    {
        var b=MakeButton(name,touch.transform,label,position,new Vector2(96,90),null);
        var rt=b.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(right?1:0,0);
        b.gameObject.AddComponent<RunTouchButton>().action=action;
    }
    public void RefreshLayout()
    {
        if(!safe)return;
        var r=Screen.safeArea;lastSafe=r;
        safe.anchorMin=new Vector2(r.xMin/Screen.width,r.yMin/Screen.height);
        safe.anchorMax=new Vector2(r.xMax/Screen.width,r.yMax/Screen.height);
        safe.offsetMin=safe.offsetMax=Vector2.zero;
    }
    public void Announce(string title,string detail)
    {
        announcedLevel=run.Level;announcedAt=Time.time;levelBannerTitle.text=title;levelBannerBody.text=detail;
    }
    void Update()
    {
        if(!run)return;
        var boss=run.ActiveBoss;bool showBoss=run.State==EndlessRun.Phase.Playing && boss && boss.Health>0;
        bossPanel.SetActive(showBoss);
        if(showBoss)
        {
            int value=Mathf.CeilToInt(boss.Health);
            if(displayedBossHealth!=value){displayedBossHealth=value;bossFill.rectTransform.anchorMax=new Vector2(boss.Health/boss.MaximumHealth,1);bossHealth.text=value+" / "+Mathf.CeilToInt(boss.MaximumHealth);}
            string title=boss.Warning?"DODGE THE CHARGE":boss.Enraged?"ENRAGED BOSS":"FRONTIER BOSS";
            if(bossTitle.text!=title)bossTitle.text=title;
        }
        pauseButton.interactable=run.State==EndlessRun.Phase.Playing || run.State==EndlessRun.Phase.Paused;
        if(lastSafe!=Screen.safeArea)RefreshLayout();
        portrait.SetActive(run.Portrait);
        touchDetected|=Input.touchCount>0;
        bool showTouch=touchDetected;
        touch.SetActive(showTouch && run.State==EndlessRun.Phase.Playing && !run.Portrait);
        help.gameObject.SetActive(!showTouch && run.State==EndlessRun.Phase.Playing);
        footer.SetActive(help.gameObject.activeSelf);
        int metres=Mathf.FloorToInt((float)run.Distance), hull=Mathf.CeilToInt(run.Health);
        if(metres!=displayedDistance || displayedLevel!=run.Level)
        {
            displayedDistance=metres;displayedLevel=run.Level;
            distance.text="LEVEL "+run.Level;
            best.text=Mathf.FloorToInt((float)run.DistanceInLevel)+" / "+EndlessProgression.LevelLength+" m  •  TOTAL "+metres+" m";
            hudRecord.text="BEST "+Mathf.Max(run.Best,metres)+" m";
            levelFill.rectTransform.anchorMax=new Vector2(run.LevelProgress,1);
        }
        if(hull!=displayedHealth)
        {
            displayedHealth=hull;healthLabel.text="HULL "+hull;
            healthFill.rectTransform.anchorMax=new Vector2(Mathf.Clamp01(run.Health/100),1);
            healthFill.color=hull<=25?new Color(1,0.43f,0.29f):cyan;
        }
        if(displayedMute!=run.Muted || previous==(EndlessRun.Phase)(-1))
        { displayedMute=run.Muted;soundLabel.text=run.Muted?"SOUND OFF":"SOUND ON"; }
        if(previous!=run.State)
        {
            menuShownAt=Time.unscaledTime;
            previous=run.State;overlay.SetActive(previous!=EndlessRun.Phase.Playing && previous!=EndlessRun.Phase.Dead);
            if(previous==EndlessRun.Phase.Ready)
            { menuEyebrow.text="THE ENDLESS FRONTIER";heading.text="ROBOT SHOOTER";body.text="Run. Jump. Keep firing.\nA new frontier with every attempt.\nEvery level hits harder.";primaryLabel.text="PLAY LEVEL 1"; }
            if(previous==EndlessRun.Phase.Paused)
            { menuEyebrow.text="TAKE A BREATHER";heading.text="LEVEL "+run.Level+" PAUSED";body.text=EndlessProgression.Region(run.Level)+"\n"+Mathf.CeilToInt((float)(EndlessProgression.LevelLength-run.DistanceInLevel))+" m to Level "+(run.Level+1);primaryLabel.text="RESUME LEVEL "+run.Level; }
            if(previous==EndlessRun.Phase.Dead)
            { menuEyebrow.text="HULL OFFLINE";heading.text="REACHED LEVEL "+run.Level;body.text=Mathf.FloorToInt((float)run.Distance)+" m travelled\nA new route. A fresh start.";primaryLabel.text="RETRY FROM LEVEL 1";deathAt=Time.unscaledTime; }
            menuRecord.text="BEST LEVEL "+run.BestLevel+"\n"+run.Best+" m";
            heroStatus.text=run.State==EndlessRun.Phase.Dead?"SYSTEM OFFLINE":run.State==EndlessRun.Phase.Paused?"STANDBY":"SYSTEM ONLINE";
        }
        if(overlay.activeSelf)
        {
            float t=Mathf.Clamp01((Time.unscaledTime-menuShownAt)/0.2f);
            menuFade.alpha=t;menuRect.anchoredPosition=new Vector2(0,Mathf.Lerp(-14,0,1-Mathf.Pow(1-t,3)));
            if(run.State==EndlessRun.Phase.Dead && menuDefeatedRobot)menuRobot.sprite=menuDefeatedRobot;
            else if(menuRobotFrames!=null && menuRobotFrames.Length>0)
            {
                int frame=(int)(Time.unscaledTime*12)%menuRobotFrames.Length;
                if(frame!=menuFrame){menuFrame=frame;menuRobot.sprite=menuRobotFrames[frame];}
            }
        }
        if(run.State==EndlessRun.Phase.Playing && announcedLevel!=run.Level)
        {
            announcedLevel=run.Level;announcedAt=Time.time;
            levelBannerTitle.text="LEVEL "+run.Level;
            levelBannerBody.text=run.Level==3?"NEW THREAT: SPLITTING ENEMIES":(run.Level>1?"Level "+(run.Level-1)+" complete  •  ":"")+EndlessProgression.Region(run.Level);
        }
        float announcementAge=Time.time-announcedAt;
        levelBanner.alpha=run.State==EndlessRun.Phase.Playing
            ? Mathf.Min(Mathf.Clamp01(announcementAge/0.18f),Mathf.Clamp01((2.8f-announcementAge)/0.4f)) : 0;
        if(run.State==EndlessRun.Phase.Dead && Time.unscaledTime-deathAt>0.6f)
        {
            if(!overlay.activeSelf){overlay.SetActive(true);menuShownAt=Time.unscaledTime;}
            run.FreezeDeath();
        }
        veil.SetActive(overlay.activeSelf);
    }
    RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max,Vector2 offMin,Vector2 offMax)
    {
        var g=new GameObject(name,typeof(RectTransform));g.transform.SetParent(parent,false);
        var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=offMin;r.offsetMax=offMax;return r;
    }
    RectTransform Panel(string name,Transform parent,Vector2 min,Vector2 max,Vector2 offMin,Vector2 offMax,Color color)
    {
        var r=Rect(name,parent,min,max,offMin,offMax);var im=r.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;return r;
    }
    Text Label(string name,Transform parent,string text,int size,Vector2 pos,Vector2 dimensions,TextAnchor align,Color color)
    {
        var r=Rect(name,parent,new Vector2(0,1),new Vector2(0,1),Vector2.zero,Vector2.zero);
        r.sizeDelta=dimensions;r.anchoredPosition=pos;
        var t=r.gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.text=text;t.alignment=align;t.color=color;t.raycastTarget=false;
        return t;
    }
    Button MakeButton(string name,Transform parent,string label,Vector2 pos,Vector2 size,UnityEngine.Events.UnityAction action)
    {
        if(touchDetected && (name=="Primary" || name=="Sound"))size.y=76;
        if(touchDetected && name=="Sound")pos.y=-370;
        var r=Panel(name,parent,new Vector2(0,1),new Vector2(0,1),Vector2.zero,Vector2.zero,accent);r.sizeDelta=size;r.anchoredPosition=pos;
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();b.targetGraphic.raycastTarget=true;
        bool main=name=="Primary" || name=="Fire";
        b.targetGraphic.color=Color.white;
        var colors=b.colors;
        colors.normalColor=main?accent:new Color(0.075f,0.18f,0.22f,0.95f);
        colors.highlightedColor=main?new Color(1,0.8f,0.45f):new Color(0.14f,0.30f,0.35f,0.98f);
        colors.pressedColor=main?new Color(1,0.63f,0.20f):new Color(0.20f,0.40f,0.43f);
        colors.selectedColor=colors.normalColor;colors.disabledColor=new Color(0.1f,0.19f,0.21f,0.5f);colors.fadeDuration=0.1f;b.colors=colors;
        var border=r.gameObject.AddComponent<Outline>();border.effectDistance=new Vector2(1,-1);border.effectColor=main?new Color(1,0.8f,0.5f,0.4f):new Color(cyan.r,cyan.g,cyan.b,0.45f);
        r.gameObject.AddComponent<RunButtonFeedback>();
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        if(action!=null)b.onClick.AddListener(action);
        var t=Label("Label",r,label,19,Vector2.zero,size,TextAnchor.MiddleCenter,main?ink:new Color(0.86f,0.96f,0.97f));
        t.resizeTextForBestFit=true;t.resizeTextMinSize=touchDetected?18:14;t.resizeTextMaxSize=touchDetected?23:19;
        t.fontStyle=FontStyle.Bold;
        t.rectTransform.anchorMin=t.rectTransform.anchorMax=new Vector2(0.5f,0.5f);
        return b;
    }
}

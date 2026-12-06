using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

public class EndlessRun : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int RobotShooter_PageInactive();
#endif
    public Playercontoller player;
    public Camera gameCamera;
    public Sprite ground, bridge, background, spike;
    public Sprite combatSpark;
    public Material bloodMaterial;
    public Sprite[] decorations;
    public GameObject[] enemies;
    public GameObject[] plants;
    public GameObject bossPrefab;
    public BossEncounter ActiveBoss { get; private set; }
    public GameObject healthPickup;
    public EndlessHUD hud;
    public enum Phase { Ready, Playing, Paused, Dead }
    public Phase State { get; private set; }
    public int Seed { get; private set; }
    public double Distance { get; private set; }
    public long Level => EndlessProgression.LevelForDistance(Distance);
    public long BestLevel => EndlessProgression.LevelForDistance(Math.Max(Best, Distance));
    public float LevelProgress => EndlessProgression.Progress(Distance);
    public double DistanceInLevel => EndlessProgression.DistanceInLevel(Distance);
    public int Best { get; private set; }
    public float Health => health.CurrentHealth;
    public int ActiveSections => sections.Count;
    public long GeneratedSections => nextSection;
    public double OriginOffset => origin;
    public bool Muted { get; private set; }
    public bool Portrait => Screen.height > Screen.width;
    playerhealth health;
    Rigidbody2D playerBody;
    readonly Queue<Transform> sections = new Queue<Transform>();
    long nextSection = -1;
    double origin;
    float cameraX = 7, previousAspect;
    Transform backdrop;
    Sprite terrainSurface;
    bool lastPortrait;
    const string BestKey = "RobotShooter.Endless.Best.v1";
    const string SoundKey = "RobotShooter.Endless.Muted.v1";

    void Awake()
    {
        Time.timeScale = 1;
        Physics2D.IgnoreLayerCollision(9,9,true);
        RunTouchButton.Clear();
        RobotCombatFX.Configure(combatSpark,bloodMaterial);
        health = player.GetComponent<playerhealth>();
        playerBody = player.GetComponent<Rigidbody2D>();
        health.Died += Die;
        Best = Mathf.Max(0, PlayerPrefs.GetInt(BestKey, 0));
        Muted = PlayerPrefs.GetInt(SoundKey, 0) != 0;
        AudioListener.volume = Muted ? 0 : 1;
        Seed = Guid.NewGuid().GetHashCode();
        player.ControlsEnabled = false;
        State = Phase.Ready;
        // Use the straight middle of the existing ground art. Rounded end caps
        // on adjoining sections otherwise look like pits despite solid collision.
        var rect=ground.rect;
        float inset=Mathf.Min(rect.width*0.2f,rect.height*0.8f);
        rect.x+=inset;rect.width-=inset*2;
        terrainSurface=Sprite.Create(ground.texture,rect,new Vector2(0.5f,0.5f),ground.pixelsPerUnit,0,SpriteMeshType.FullRect);
        terrainSurface.name="Continuous ground surface";
        backdrop = SpriteObject("Desert sky", background, transform, new Vector2(7, 3), new Vector2(48, 15), -100).transform;
        backdrop.GetComponent<SpriteRenderer>().color=new Color(0.86f,0.94f,0.96f);
        GenerateAhead();
        hud.Bind(this);
        Time.timeScale = 0;
    }
    public void Begin()
    {
        if (Portrait) return;
        State = Phase.Playing; Time.timeScale = 1; player.ControlsEnabled = true; RunTouchButton.Clear();
    }
    public void TogglePause()
    {
        if (State == Phase.Ready || State == Phase.Dead) return;
        State = State == Phase.Playing ? Phase.Paused : Phase.Playing;
        Time.timeScale = State == Phase.Playing ? 1 : 0;
        player.ControlsEnabled = State == Phase.Playing;
        player.ClearInput(); RunTouchButton.Clear();
    }
    public void ToggleSound()
    {
        Muted = !Muted; AudioListener.volume = Muted ? 0 : 1;
        PlayerPrefs.SetInt(SoundKey, Muted ? 1 : 0); PlayerPrefs.Save();
    }
    public void ShowBoss(BossEncounter boss)
    {
        if(ActiveBoss==boss)return;
        ActiveBoss=boss;hud.Announce("BOSS APPROACHING","Jump the charge. Keep firing.");
    }
    public void HideBoss(BossEncounter boss){if(ActiveBoss==boss)ActiveBoss=null;}
    public void BossDefeated(BossEncounter boss)
    {
        HideBoss(boss);health.addHealth(25);SaveBest();hud.Announce("BOSS DEFEATED","Hull repaired. The frontier continues.");
    }
    public void Retry() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    void Die()
    {
        if (State == Phase.Dead) return;
        State = Phase.Dead; RunTouchButton.Clear(); SaveBest();
        // Keep a brief death effect visible, then freeze via the unscaled HUD timer.
    }
    public void FreezeDeath() { if (State == Phase.Dead) Time.timeScale = 0; }
    void SaveBest()
    {
        int value = (int)Math.Min(int.MaxValue, Math.Floor(Distance));
        if (value > Best) { Best = value; PlayerPrefs.SetInt(BestKey, Best); PlayerPrefs.Save(); }
    }
    void Update()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // A hidden browser tab may still report Unity focus, especially when
        // runInBackground is enabled. Check the browser's visibility directly.
        if(State==Phase.Playing && RobotShooter_PageInactive()!=0)
        {
            OnApplicationFocus(false);
            return;
        }
#endif
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        if (Portrait && State == Phase.Playing) TogglePause();
        if (State != Phase.Playing) return;
        Distance = Math.Max(Distance, origin + playerBody.position.x - EndlessProgression.StartX);
        if (playerBody.position.y < -8) health.makeDaed();
        GenerateAhead();
        float left = cameraX - HalfWidth;
        if (playerBody.position.x < left + 0.5f)
        {
            var b = player.GetComponent<Rigidbody2D>();
            b.position = new Vector2(left + 0.5f, b.position.y);
        }
        while (sections.Count > 0 && sections.Peek().position.x + EndlessLayout.Length < left - 12)
            Destroy(sections.Dequeue().gameObject);
        if (playerBody.position.x > 2048) ShiftOrigin(1920);
        if (lastPortrait != Portrait) { lastPortrait = Portrait; hud.RefreshLayout(); }
    }
    float HalfWidth => gameCamera.orthographicSize * Mathf.Max(1.33f, gameCamera.aspect);
    void LateUpdate()
    {
        // Follow the rendered/interpolated pose rather than the 50 Hz body
        // position, otherwise camera motion makes smooth sprites visibly jerk.
        cameraX = Mathf.Max(cameraX, player.transform.position.x + 4);
        gameCamera.transform.position = new Vector3(cameraX, 2.8f, -20);
        backdrop.position = new Vector3(cameraX, 3, 5);
        if (Mathf.Abs(previousAspect - gameCamera.aspect) > 0.01f)
        {
            previousAspect = gameCamera.aspect;
            float scale = Mathf.Max((HalfWidth*2+4)/background.bounds.size.x, (gameCamera.orthographicSize*2+2)/background.bounds.size.y);
            backdrop.localScale = new Vector3(scale,scale,1);
            hud.RefreshLayout();
        }
    }
    void GenerateAhead()
    {
        while (nextSection * (double)EndlessLayout.Length + EndlessProgression.StartX - origin < cameraX + HalfWidth + 48)
        {
            CreateSection(nextSection);
            nextSection++;
        }
    }
    void CreateSection(long index)
    {
        var layout = EndlessLayout.Generate(Seed, index);
        float gravity = Mathf.Abs(Physics2D.gravity.y * player.GetComponent<Rigidbody2D>().gravityScale);
        if (!EndlessLayout.IsTraversable(layout, player.maxspeed, player.JumpVelocity, gravity))
            throw new InvalidOperationException("Generated route exceeds player jump reach.");
        var root = new GameObject("Level " + layout.level + " / Sector " + index).transform;
        root.SetParent(transform);
        root.position = new Vector3((float)(index * (double)EndlessLayout.Length + EndlessProgression.StartX - origin), 0);
        sections.Enqueue(root);
        if (layout.gapWidth == 0) Floor(root, 0, 24, 0, terrainSurface);
        else
        {
            Floor(root, 0, layout.gapStart, 0, terrainSurface);
            Floor(root, layout.gapStart + layout.gapWidth, 24 - layout.gapStart - layout.gapWidth, 0, terrainSurface);
            if (layout.bridge) Floor(root, layout.gapStart - 0.15f, layout.gapWidth + 0.3f, 0, bridge, 0.3f);
        }
        var route=layout.boss?EndlessLayout.RouteKind.None:EndlessLayout.RouteFor(Seed,index);
        Vector2 perch=AddUpperRoute(root,route,index);
        if (decorations.Length > 0)
        {
            var sprite = decorations[layout.decoration % decorations.Length];
            float height = 1.2f + layout.decoration * 0.25f;
            SpriteObject("Scenery", sprite, root, new Vector2(2, height / 2), new Vector2(height * sprite.bounds.size.x / sprite.bounds.size.y, height), -5);
        }
        if (layout.hazard)
        {
            var hazard = SpriteObject("Spikes", spike, root, new Vector2(12, 0.25f), new Vector2(0.9f, 0.5f), 1);
            var col = hazard.AddComponent<BoxCollider2D>(); col.size = spike.bounds.size * 0.75f; col.isTrigger = true;
            hazard.AddComponent<RunHazard>();
        }
        int living=0;foreach(var actor in GetComponentsInChildren<ememyhealth>())if(!actor.IsDead)living++;
        for (int i=0; i<layout.enemies && living<24; i++,living++)
        {
            float x = i == 0 ? 17 : i == 1 ? 21 : 5;
            bool usePlant=plants!=null && plants.Length>0 && index>0 && index%3==2;
            var pool=usePlant?plants:enemies;
            var source=pool[EndlessLayout.EnemyVariant(Seed,index,i,pool.Length)];
            var enemy = Instantiate(source, root);
            if(usePlant && i==0 && perch!=Vector2.zero)x=perch.x;
            enemy.transform.localPosition = new Vector3(x,usePlant && i==0?perch.y+0.05f:0.05f,0);
            var movement=enemy.GetComponent<enemyMovement>();
            var profile=enemy.GetComponent<EnemyArchetype>();
            movement.Espeed=Mathf.Min(3.5f,layout.speed*(profile?profile.speedMultiplier:1));
            movement.chrgeTime=layout.chargeDelay;
            enemy.GetComponent<ememyhealth>().SetMaximumHealth(layout.enemyHealth*(profile?profile.healthMultiplier:1));
            enemy.GetComponent<enemyDamage>().damage=Mathf.Min(30,layout.damage*(profile?profile.damageMultiplier:1));
            var splitSource=usePlant?enemies[EndlessLayout.EnemyVariant(Seed,index,i,enemies.Length)]:source;
            enemy.AddComponent<EnemyDeathSpawn>().Configure(this,root,splitSource,layout.level,EndlessLayout.SplitsOnDeath(Seed,index,i));
        }
        if(layout.boss && bossPrefab)
        {
            var boss=Instantiate(bossPrefab,root);boss.transform.localPosition=new Vector3(18,0.05f,0);
            boss.GetComponent<ememyhealth>().SetMaximumHealth(Mathf.Min(1200,180+45*(float)Math.Log(layout.level,2)));
            boss.GetComponent<enemyDamage>().damage=Mathf.Min(30,layout.damage*1.6f);
            boss.GetComponent<BossEncounter>().Configure(this,layout.level);
        }
        if (layout.health && healthPickup)
        {
            var pickup = Instantiate(healthPickup, root);
            pickup.transform.localPosition = new Vector3(7.5f, 1.1f, 0);
        }
    }
    Vector2 AddUpperRoute(Transform owner,EndlessLayout.RouteKind route,long index)
    {
        if(route==EndlessLayout.RouteKind.None)return Vector2.zero;
        float rewardX=15,rewardY=2.7f;
        Vector2 perch=new Vector2(16,1.8f);
        switch(route)
        {
            case EndlessLayout.RouteKind.Overpass:
                Floor(owner,3,3.8f,1.8f,bridge,0.25f,true);
                Floor(owner,8,4,3.1f,bridge,0.25f,true);
                Floor(owner,14,4,1.8f,bridge,0.25f,true);rewardX=10;rewardY=3.55f;break;
            case EndlessLayout.RouteKind.Lift:
                Floor(owner,3,3.5f,1.8f,bridge,0.25f,true);
                var lift=Floor(owner,8,4,2.1f,bridge,0.25f,true);
                lift.AddComponent<RunMovingPlatform>().Configure(new Vector2(0,0.4f),3.8f,(Seed&15)*0.1f+(index%8)*0.2f);
                Floor(owner,15,4,2.4f,bridge,0.25f,true);rewardX=16;rewardY=2.85f;perch=new Vector2(18,2.4f);break;
            case EndlessLayout.RouteKind.Shuttle:
                var shuttle=Floor(owner,5,4,1.8f,bridge,0.25f,true);
                shuttle.AddComponent<RunMovingPlatform>().Configure(new Vector2(1.8f,0),4.5f,(Seed&15)*0.1f+(index%8)*0.2f);
                Floor(owner,13,4,1.8f,bridge,0.25f,true);rewardY=2.25f;break;
            case EndlessLayout.RouteKind.Supply:
                Floor(owner,4,4,1.8f,bridge,0.25f,true);
                Floor(owner,12,5,2.4f,bridge,0.25f,true);rewardX=13.5f;rewardY=2.85f;perch=new Vector2(16,2.4f);break;
        }
        if(index%4==2 && healthPickup)
        {
            var reward=Instantiate(healthPickup,owner);reward.name="Upper route repair";
            reward.transform.localPosition=new Vector3(rewardX,rewardY,0);
        }
        return perch;
    }
    public int SpawnSplitChildren(GameObject source,Transform owner,Vector3 position,EndlessProgression.Difficulty difficulty)
    {
        int total=0,inSection=0;
        foreach(var health in GetComponentsInChildren<ememyhealth>())if(!health.IsDead){total++;if(health.transform.parent==owner)inSection++;}
        int capacity=Mathf.Min(2,Mathf.Min(24-total,4-inSection));if(capacity<=0)return 0;
        float away=position.x>=playerBody.position.x?1:-1;int spawned=0;
        foreach(float offset in new[]{0.8f,1.6f,-0.8f,-1.6f})
        {
            float x=position.x+offset*away;
            float localX=owner.InverseTransformPoint(new Vector3(x,position.y,0)).x;
            if(localX<1 || localX>23 || Mathf.Abs(x-playerBody.position.x)<1.6f)continue;
            Vector2 cast=new Vector2(x,position.y+1.2f);
            var floor=Physics2D.Raycast(cast,Vector2.down,3,1<<8);
            var left=Physics2D.Raycast(cast+Vector2.left*0.36f,Vector2.down,3,1<<8);
            var right=Physics2D.Raycast(cast+Vector2.right*0.36f,Vector2.down,3,1<<8);
            if(!floor || !left || !right || Mathf.Abs(left.point.y-floor.point.y)>0.12f || Mathf.Abs(right.point.y-floor.point.y)>0.12f)continue;
            bool blocked=false;
            foreach(var actor in owner.GetComponentsInChildren<ememyhealth>())if(!actor.IsDead && Mathf.Abs(actor.transform.position.x-x)<0.75f && Mathf.Abs(actor.transform.position.y-floor.point.y)<1.2f)blocked=true;
            foreach(var hazard in owner.GetComponentsInChildren<RunHazard>())if(Mathf.Abs(hazard.transform.position.x-x)<0.85f)blocked=true;
            if(blocked)continue;
            var child=Instantiate(source,new Vector3(x,floor.point.y+0.12f,0),Quaternion.identity,owner);
            child.name=source.name+" Scout";child.transform.localScale*=0.62f;
            child.AddComponent<EnemySpawnAnimation>().Begin(child.GetComponentInChildren<SpriteRenderer>());
            var hp=child.GetComponent<ememyhealth>();hp.SetMaximumHealth(Mathf.Max(15,difficulty.health*0.35f));hp.drop=false;
            var movement=child.GetComponent<enemyMovement>();movement.Espeed=Mathf.Min(3.5f,difficulty.speed*1.15f);movement.chrgeTime=Mathf.Max(0.35f,difficulty.chargeDelay);
            var damage=child.GetComponent<enemyDamage>();damage.damage=difficulty.damage*0.6f;damage.ArmAfter(0.65f);
            child.GetComponent<Rigidbody2D>().linearVelocity=Vector2.up*2;
            RobotCombatFX.Impact(child.transform.position+Vector3.up*0.3f,owner,false,0,5);
            if(++spawned>=capacity)break;
        }
        return spawned;
    }
    GameObject Floor(Transform owner, float x, float width, float top, Sprite sprite, float height=2.5f, bool oneWay=false)
    {
        var obj = SpriteObject("Terrain", sprite, owner, new Vector2(x + width/2, top-height/2), new Vector2(width, height), 0);
        obj.layer = 8;
        var c = obj.AddComponent<BoxCollider2D>(); c.size = sprite.bounds.size;
        if (oneWay)
        {
            c.usedByEffector = true;
            obj.AddComponent<PlatformEffector2D>().useOneWay = true;
        }
        return obj;
    }
    static GameObject SpriteObject(string name, Sprite sprite, Transform owner, Vector2 position, Vector2 size, int order)
    {
        var obj = new GameObject(name); obj.transform.SetParent(owner, false);
        var r = obj.AddComponent<SpriteRenderer>(); r.sprite = sprite; r.sortingOrder = order;
        obj.transform.localScale = new Vector3(size.x/sprite.bounds.size.x, size.y/sprite.bounds.size.y, 1);
        obj.transform.localPosition = new Vector3(position.x, position.y, 0) - Vector3.Scale(sprite.bounds.center, obj.transform.localScale);
        return obj;
    }
    void ShiftOrigin(float amount)
    {
        foreach (var section in sections) section.position -= Vector3.right * amount;
        foreach(var platform in GetComponentsInChildren<RunMovingPlatform>())platform.ShiftOrigin();
        foreach (var enemy in GetComponentsInChildren<enemyMovement>()) enemy.ShiftOrigin(amount);
        foreach (var projectile in FindObjectsByType<projecttilecontroller>())
            projectile.transform.position -= Vector3.right * amount;
        // Clear interpolation history as well as the physics position. Otherwise
        // SyncTransforms can restore the pre-shift visual pose into the body.
        var interpolation=playerBody.interpolation;
        playerBody.interpolation=RigidbodyInterpolation2D.None;
        var position=playerBody.position-Vector2.right*amount;
        playerBody.position=position;
        player.transform.position=new Vector3(position.x,position.y,0);
        playerBody.interpolation=interpolation;
        cameraX -= amount; origin += amount;
        Physics2D.SyncTransforms();
    }
    void OnApplicationFocus(bool focus) { if (!focus) { if(State == Phase.Playing)TogglePause(); SaveBest(); } }
    void OnApplicationPause(bool paused) { if (paused && State == Phase.Playing) TogglePause(); if(paused)SaveBest(); }
    void OnDestroy() { if(health)health.Died-=Die; if(terrainSurface)Destroy(terrainSurface); RobotCombatFX.ResetArt(); Time.timeScale=1; RunTouchButton.Clear(); }
    void OnApplicationQuit() { SaveBest(); }
}

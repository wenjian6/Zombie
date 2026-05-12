using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;
using Object = UnityEngine.Object;

public class DataMgr 
{
    private static DataMgr _instance = new DataMgr();
    public static DataMgr Instance => _instance;
    public MusicData musicData;
    public RoleInfo nowRoleInfo; // 玩家当前所选角色的信息
    public readonly List<RoleInfo> roleInfos; // 所有角色信息，该信息只从硬盘中读取,不会将其写入硬盘
    public readonly List<MonsterInfo> monsterInfos; // 所有怪物信息，该信息只从硬盘中读取，不会将其写入硬盘
    public readonly StatueInfo statueInfo; // 雕像信息，该信息只从硬盘中读取，不会将其写入硬盘
    public readonly PlayerInfo playerInfo; // 玩家信息
    public AudioClip roleHurtAudioClip; // 玩家受伤音效
    public AudioClip parryAudioClip; // 招架音效
    public Object script;// 某个脚本引用
    
    private DataMgr()
    {
        // 加载数据
        // 音乐数据
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");
        // 所有角色数据
        roleInfos = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfos");
        // 所有怪物数据
        monsterInfos = JsonMgr.Instance.LoadData<List<MonsterInfo>>("MonsterInfos");
        // 所有雕像数据
        statueInfo = JsonMgr.Instance.LoadData<StatueInfo>("StatueInfo");
        // 玩家信息
        playerInfo = JsonMgr.Instance.LoadData<PlayerInfo>("PlayerInfo");
        // 玩家受伤音效
        roleHurtAudioClip = Resources.Load<AudioClip>("Music/RoleHurt");
        // 招架音效
        parryAudioClip = Resources.Load<AudioClip>("Music/Parry");
    }
    
    // 存储音乐数据
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData, "MusicData");
    }
    
    // 存储玩家信息
    public void SavePlayerInfo()
    {
        JsonMgr.Instance.SaveData(playerInfo, "PlayerInfo");
    }

    // 注册某个脚本引用
    public void RegisterScript(Object script)
    {
        this.script = script;
    }
}

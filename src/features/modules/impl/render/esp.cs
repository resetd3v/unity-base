using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// <rotate=45><size="50"><color=#FF69B4><alpha=#55>meow
namespace plugin.features.modules.impl.render;
public class Esp() : Module("Esp", Category.RENDER, "", KeyCode.K, true) {
    public static Camera camera;

    public override void OnRender()
    {
        camera = GetCamera();
        if (!camera || !Cache.selfPlayer) return;
        
        #region players
        // List<PlayerValues> players = GetPlayers();
        List<PlayerController> players = GetPlayers();
        players.ForEach((playerGo) =>
        {
            PlayerProfile pp = playerGo.GetComponent<PlayerProfile>();
            if (playerGo.gameObject == Cache.selfPlayer) return;
            
            Vector3 head = playerGo.gameObject.transform.position;
            Vector3 headPos = camera.WorldToScreenPoint(head);
            headPos.y = Screen.height - headPos.y;
            if (headPos.z <= 0) return;
            if (playerGo.gameObject != Cache.aimTarg)
                Render.DrawLine(new Vector2(Screen.width/2, Screen.height/2), headPos, Color.green, 1f);

            string txt = $"{pp.playerName}";
            // string txt2 = Math.Round(Vector3.Distance(Cache.selfPlayer.transform.position, head)).ToString();
            
            // midpoint
            Vector3 pos = camera.WorldToScreenPoint(Vector3.Lerp(head, playerGo.transform.position, 0.5f));
            pos.y = Screen.height - pos.y;
            Render.DrawString(pos, txt);
            pos.y += 15;
            // Render.DrawString(pos, txt2);
        });
        #endregion
        
        #region items
        // List<ItemBehaviour> items = GetItems();
        // items.ForEach(item =>
        // {
        //     string txt = $"{item.weaponName}\n{Math.Round(Vector3.Distance(Cache.selfPlayer.transform.position, item.transform.position))}";
        //     
        //     Vector3 pos3 = item.transform.position;
        //     
        //     Vector3 pos = camera.WorldToScreenPoint(pos3);
        //     pos.y = Screen.height - pos.y;
        //     if (pos.z <= 0) return;
        //     
        //     Render.DrawString(pos, txt);
        // });
        #endregion

        #region spawners
        // List<ItemSpawner> spawners = GetSpawners();
        // spawners.ForEach(spawner =>
        // {
        //     string txt = "spawner"; //$"{spawner.itemToSpawn.name}\n{Math.Round(Vector3.Distance(Cache.selfPlayer.transform.position, spawner.transform.position))}";
        //     
        //     Vector3 pos3 = spawner.transform.position;
        //     
        //     Vector3 pos = camera.WorldToScreenPoint(pos3);
        //     pos.y = Screen.height - pos.y;
        //     if (pos.z <= 0) return;
        //     
        //     Render.DrawString(pos, txt);
        // });
        #endregion
    }

    public override void OnSceneChange(Scene scene, LoadSceneMode mode) {
        camera = GetCamera();
    }

    private static List<PlayerController> GetPlayers() => [..GameObject.FindObjectsByType<PlayerController>(FindObjectsSortMode.None)];
    private static Camera GetCamera() => Camera.main;
}
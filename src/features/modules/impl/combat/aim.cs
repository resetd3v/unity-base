// pasted cuz how do aimbot in unity

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace plugin.features.modules.impl.combat;
public class Aim() : Module("Aimbot", Category.COMBAT, "", KeyCode.K, true) {
    // trol
    [DllImport("user32.dll")]
    static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);

    
    public Camera camera;
    public static LayerMask layerMask = 2049; //18103;//67656;//2049;//11;

    // erm so i can access my modules classes from unity explorer but just not erm properly (they are bugged as destroyed prob cuz they extend monobehav)
    // so static abuse here to "debug" and "config"
    public static float fov = 100f;
    public static float headOffset = 0.15f;
    public static float baseSmoothing = 1; //2
    public static float minSmoothing = 0.5f;
    public static float maxSmoothing = 5f;
    public static float maxDistance = 50f;
    
    // public static GameObject aimTarget;
    public static Vector2 aimTargetV = Vector2.zero;


    public override void OnEnable()
    {
        camera = GetCamera();
    }
    
    public override void OnUpdate()
    {
        camera = GetCamera();
        if (!camera || !Cache.selfPlayer) return;
        List<GameObject> players = GetPlayers();
        
        float curDist = 9999999f;
        // GameObject aimTarget = null;
        // Vector2 aimTargetV = Vector2.zero;
        Cache.aimTarg = null;
        aimTargetV = Vector2.zero;
        foreach (GameObject player in players)
        {
            PlayerHealth playerHealth = player.gameObject.GetComponent<PlayerHealth>();
            // dead
            if (!playerHealth || playerHealth.isKilled || playerHealth.health <= 0) continue;

            PlayerValues pv = playerHealth.playerValues; //player.GetComponent<PlayerValues>();
            if (!pv) continue;
            if (TeamCheck(Cache.selfPlayer.GetComponent<PlayerValues>(), pv)) continue;
            
            FirstPersonController fps =  player.GetComponent<FirstPersonController>();

            // Vector3 head = pv.transform.position;
            // FieldInfo fi2 = pv.GetType().GetField("head",
            //     BindingFlags.NonPublic | BindingFlags.Instance);
            // if (fi2 != null)
            // {
            //     head = ((Transform) fi2.GetValue(pv)).position;
            // }
            Vector3 head = pv.transform.position;
            FieldInfo fi2 = playerHealth.controller.GetType().GetField("animator",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (fi2 != null)
            {
                head = ((Animator) fi2.GetValue(playerHealth.controller)).GetBoneTransform(HumanBodyBones.Head).position;
            }

            head.y -= headOffset;
            Vector3 screenPos = camera.WorldToScreenPoint(head);
            screenPos.y = Screen.height - screenPos.y;
            if (screenPos.z <= 0) continue;
        
            float fovDist = Math.Abs(Vector2.Distance(new Vector2(screenPos.x, screenPos.y), new Vector2((Screen.width / 2), (Screen.height / 2)))); //Screen.height - 
            if (fovDist > fov) continue;
            if (!VisibleCheck(camera.transform.position, camera.transform.forward)) continue;
            if (fovDist > curDist) continue;
        
            curDist = fovDist;
            //aimTarget = player; //new Vector2(screenPos.x, screenPos.y);
            Cache.aimTarg = player;
            aimTargetV = new Vector2(screenPos.x, screenPos.y);
        }
        
        //if (aimTarget != null)
        if (aimTargetV != Vector2.zero)
        {
            double distX = aimTargetV.x - Screen.width / 2.0f;
            double distY = aimTargetV.y - Screen.height / 2.0f;
        
            distX /= baseSmoothing;
            distY /= baseSmoothing;
        
            if (Input.GetKey(KeyCode.Mouse4)) mouse_event(0x0001, (int)distX, (int)distY, 0, 0);
            ///if (Input.GetKey(KeyCode.Mouse4)) Rotate(aimTarget);
        }
        
    }

    public override void OnRender()
    {
        if (!camera || !camera.transform) return;
        // p1000 targethud
        if (Cache.aimTarg) DrawTarg();
    }

    private void DrawTarg()
    {
        PlayerHealth playerHealth = Cache.aimTarg.GetComponent<PlayerHealth>();
        
        Vector3 head = playerHealth.transform.position;
        FieldInfo fi2 = playerHealth.controller.GetType().GetField("animator",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (fi2 != null)
        {
            head = ((Animator) fi2.GetValue(playerHealth.controller)).GetBoneTransform(HumanBodyBones.Head).position;
        }
        
        head.y -= headOffset;
        Vector3 pos = camera.WorldToScreenPoint(head);
        pos.y = Screen.height - pos.y;
        if (pos.z <= 0) return;
        
        Render.DrawString(new Vector2(Screen.width/2  + 25, Screen.height/2  + 10), playerHealth.playerValues.playerClient.PlayerName);
        Render.DrawString(new Vector2(Screen.width/2  + 25, Screen.height/2  + 25), Mathf.Ceil(playerHealth.health / 4f * 100f).ToString());
        Render.DrawLine(new Vector2(Screen.width/2, Screen.height/2), pos, (Input.GetKey(KeyCode.Mouse4)) ? Color.red : Color.magenta, 1f);
    }


    // fuck this shit
    // private void Rotate( targetPlayer)
    // {
    //     Vector3 targetDirection = targetPlayer.head.transform.position - camera.transform.position;
    //     if (targetDirection == Vector3.zero) return;
    //
    //     Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
    //     camera.transform.rotation = targetRotation;//Quaternion.Slerp(camera.transform.rotation, targetRotation, Time.deltaTime * 2);
    //
    //     //float dist = targetDirection.magnitude;
    //     //float smoothing = Mathf.Lerp(maxSmoothing, minSmoothing, dist / maxDistance);
    //     //smoothing = Mathf.Clamp(smoothing, minSmoothing, maxSmoothing);
    //     //camera.transform.rotation = Quaternion.Slerp(camera.transform.rotation, targetRotation, Time.deltaTime * smoothing);
    // }

    private bool TeamCheck(PlayerValues self, PlayerValues target)
    {
        int teamId = ScoreManager.Instance.GetTeamId(target.playerClient.PlayerId);
        int teamId2 = ScoreManager.Instance.GetTeamId(self.playerClient.PlayerId);
        return teamId == teamId2;
    }

    // fuck this shit
    // raycastHit2.transform.root.TryGetComponent<PlayerHealth>(out this.enemyHealth) dmg indicators
    private bool VisibleCheck(Vector3 startPos, Vector3 targetPos)
    {
        return true;
        // Debug.DrawRay(startPos, new Vector3(targetPos.x, 0f, targetPos.z), Color.red, 1f);
        // return Physics.Raycast(startPos, targetPos + new Vector3(5, 5, 5), out RaycastHit hit, float.PositiveInfinity, layerMask) &&
        //        (hit.transform.root.CompareTag("Player")
        //            ? hit.transform.root.TryGetComponent<PlayerHealth>(out PlayerHealth ph) ? 1 : 0
        //            : hit.transform.GetComponentInParent<PlayerHealth>() ? 1 : 0
        //        ) != 0;
        // return Physics.Raycast(startPos, targetPos, out hit, float.PositiveInfinity, layerMask);
        //return Physics.Raycast(startPos, targetPos, 9999f);
    }
    
    private List<GameObject> GetPlayers() => new List<GameObject>(GameObject.FindGameObjectsWithTag("Player"));
    private Camera GetCamera() => Settings.Instance.localPlayer?.playerCamera;
    
    // private Camera GetCamera() => FirstPersonController.instance?.playerCamera;
    // private List<PlayerValues> GetPlayers() => new List<PlayerValues>(FindObjectsOfType<PlayerValues>()).Where(player => player && player.playerClient).ToList();
}
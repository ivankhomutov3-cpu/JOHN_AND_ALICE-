using UnityEngine;
public class CameraMode : MonoBehaviour {
    public Transform player; public Camera gameCamera; public bool firstPerson; public float followSpeed=8f;
    public void ToggleCamera(){firstPerson=!firstPerson;}
    void LateUpdate(){if(!player||!gameCamera)return; Vector3 off=firstPerson?new Vector3(0,1.65f,.12f):new Vector3(0,3.2f,-5.5f); Vector3 pos=player.position+player.rotation*off;
      gameCamera.transform.position=Vector3.Lerp(gameCamera.transform.position,pos,followSpeed*Time.deltaTime);
      Quaternion rot=firstPerson?player.rotation:Quaternion.LookRotation(player.position+Vector3.up*1.4f-gameCamera.transform.position);
      gameCamera.transform.rotation=Quaternion.Slerp(gameCamera.transform.rotation,rot,followSpeed*Time.deltaTime);}
}

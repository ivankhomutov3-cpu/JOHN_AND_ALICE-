using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour {
    public float moveSpeed = 5.5f, turnSpeed = 12f;
    public Transform cameraTransform;
    CharacterController controller;
    float moveX, moveY;
    void Awake(){ controller=GetComponent<CharacterController>(); if(!cameraTransform && Camera.main) cameraTransform=Camera.main.transform; }
    void Update(){
        Vector3 input=Vector3.ClampMagnitude(new Vector3(moveX,0,moveY),1f);
        Vector3 f=cameraTransform?cameraTransform.forward:Vector3.forward, r=cameraTransform?cameraTransform.right:Vector3.right;
        f.y=0; r.y=0; f.Normalize(); r.Normalize(); Vector3 dir=f*input.z+r*input.x;
        controller.SimpleMove(dir*moveSpeed);
        if(dir.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),turnSpeed*Time.deltaTime);
    }
    public void SetMoveX(float v){moveX=Mathf.Clamp(v,-1,1);} public void SetMoveY(float v){moveY=Mathf.Clamp(v,-1,1);}
}

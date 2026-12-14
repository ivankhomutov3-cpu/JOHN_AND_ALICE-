using UnityEngine; using UnityEngine.EventSystems;
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
 public enum Axis{X,Y} public PlayerMotor motor; public Axis axis; public float value;
 public void OnPointerDown(PointerEventData e){Set(value);} public void OnPointerUp(PointerEventData e){Set(0);} public void OnPointerExit(PointerEventData e){Set(0);} void OnDisable(){Set(0);} void Set(float v){if(!motor)return;if(axis==Axis.X)motor.SetMoveX(v);else motor.SetMoveY(v);}
}

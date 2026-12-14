using UnityEngine;
[System.Serializable] public class Mission { public string title; [TextArea] public string description; public bool completed; }
public class MissionManager : MonoBehaviour {
 public Mission[] missions={new Mission{title="Новая жизнь",description="Познакомься с городом."},new Mission{title="Первое дело",description="Выполни первое поручение."},new Mission{title="Город мечты",description="Исследуй центр города."},new Mission{title="Опасные знакомства",description="Встреться с новым персонажем."},new Mission{title="Большая погоня",description="Пройди сюжетную погоню."},new Mission{title="Тайна Алисы",description="Узнай больше об Алисе."},new Mission{title="Предательство",description="Раскрой неожиданный поворот."},new Mission{title="Последний шанс",description="Прими важное решение."},new Mission{title="Война за город",description="Заверши большую сюжетную главу."},new Mission{title="Новая судьба",description="Заверши историю Джона и Алисы."}};
 public int CurrentMission{get;private set;} public Mission GetCurrentMission(){return missions==null||missions.Length==0?null:missions[Mathf.Clamp(CurrentMission,0,missions.Length-1)];}
 public void CompleteCurrentMission(){if(missions==null||CurrentMission>=missions.Length)return;missions[CurrentMission].completed=true;CurrentMission++;}
}

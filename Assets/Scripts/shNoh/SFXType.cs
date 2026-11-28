using UnityEngine;

public enum SFXType
{
    // TODO : 예시로 작성된 열거형은 삭제하겠습니다.
    
    // 0 ~ 99 : UI 효과음
    TouchButton = 0,
    
    // 100 ~ 199 : 인터페이스 효과음
    ShowEnhance = 100, // 강화 제공창에서 강화를 보여줄 때
    RulletRotate, // 룰렛이 돌아갈 때
    
    // 200 ~ 299 : 플레이어 효과음
    PlayerHit = 200,
    PlayerThrowWeapon,
    
    // 400 ~ : 몬스터 효과음
    MonsterHit = 400,
}

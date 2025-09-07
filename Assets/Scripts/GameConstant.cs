using System.Collections.Generic;

public static class GameConstant
{
    public static string playerTag = "Player";
    public static string groundTag = "Ground";

    public const float playerSpeed = 6.5f;
    public const int maxJumpCount = 1;
    public const float playerJumpForce = 13f;
    public const float playerGravityMultiplier = 2f;
    public const float playerFallMultiplier = 4f;

    public const float textTypingSpeed = 0.05f;

    public const string fakeTrigger = "Fake";
    public const string resetTrigger = "Reset";

    public static List<string> stageName = new() {
    "튜토리얼", //0
    "보안 시스템 가동", //1
    "수집요소", // 2
    "외유내강", // 3
    "심령스팟", // 4
    "깨시조아", // 5
    "층간소음", // 6
    "훌륭한 대화수단", // 7
    "오늘 비 안 온다고 했는데?", //8
    "미션 임파서블"}; //9

    public const float playerDieTimer = 0.3f;

    public const int startSpikeTrapStage = 1;
    public const int buttonStage = 2;
    public const int flipBoardStage = 3;
    public const int playerDieWhenStopStage = 4;
    public const int hiddenSpikeStage = 5;
    public const int playerJumpLimitStage = 6;
    public const int playerJumpLimitCount = 50;
    public const int playerMoveFlipStage = 7;
}

//vertical, hidden spi
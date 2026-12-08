using UnityEngine;


public enum ItemType
{
  GoldBallChanceIncrease,
  DispenserFirerateIncrease,
  MatchThreeChanceIncrease,
  Redball,
  RewardingPins,
  SilverPinsPoint,
  FinalPointsMultipiler,
  StartTimeIncrease,
  SilverHopperReturnGoldBall,
  Tiger,
  GoldHopperDoublePoint,
  AllRewardingPinsAtStart,
  GuaranteeFirstMatchThree,
  ExcessPointsCarry,
  GlorpBall,
}

[CreateAssetMenu(fileName = "Item", menuName = "Items/Item")]
public class Item : ScriptableObject
{
  public GameObject icon;
  public ItemType IType;
  public float value;
  public string title;

  [TextArea]
  public string description;
}

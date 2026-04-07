using System;

namespace Domain;

public class CreditCard : BaseEntity
{
  public CreditCard(int userId, int cardNumber, int cvv, string expireDate, string cardHolderName)
  {
    UserId = userId;
    CardNumber = cardNumber;
    CVV = cvv;
    ExpireDate = expireDate;
    CardHolderName = cardHolderName;
  }

  public int UserId { get; private set; }
  public int CardNumber { get; private set; }
  public int CVV { get; private set; }
  public string ExpireDate { get; private set; }
  public string CardHolderName { get; private set; }
}

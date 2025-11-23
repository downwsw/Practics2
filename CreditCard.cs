using System;

namespace Practics2
{
    class CreditCard
    {
        private string cardNumber;
        private string cvc;
        private DateTime expirationDate;
        public string OwnerName { get; set; }

        public string CardNumber
        {
            get
            {
                return cardNumber;
            }
            set
            {
                if (value.Length != 16)
                {
                    throw new Exception("Card number must be 16 digits!");
                }
                
                for (int i = 0; i < value.Length; i++)
                {
                    if (value[i] < '0' || value[i] > '9')
                    {
                        throw new Exception("Card number must contain only digits!");
                    }
                }

                cardNumber = value;
            }
        }

        public string CVC
        {
            get
            {
                return cvc;
            }
            set
            {
                if (value.Length != 3)
                {
                    throw new Exception("CVC must be 3 digits!");
                }

                for (int i = 0; i < value.Length; i++)
                {
                    if (value[i] < '0' || value[i] > '9')
                    {
                        throw new Exception("CVC must contain only digits!");
                    }
                }

                cvc = value;
            }
        }

        public DateTime ExpirationDate
        {
            get
            {
                return expirationDate;
            }
            set
            {
                if (value < DateTime.Now)
                {
                    throw new Exception("Card is expired!");
                }
                expirationDate = value;
            }
        }

        public CreditCard(string number, string name, string cvcCode, DateTime date)
        {
            CardNumber = number;
            OwnerName = name;
            CVC = cvcCode;
            ExpirationDate = date;
        }

        public override string ToString()
        {
            return "Card: " + CardNumber + ", Owner: " + OwnerName + ", Exp: " + ExpirationDate;
        }
    }
}

using System.Data;

namespace YCClientMessages
{
    class CHelper
    {
        public static string GetUserName(int userNumber)
        {
            string res = string.Empty;
            if(userNumber == 0)
            {
                res = "الإدارة";
            }
            else
            {
                res = "العميل";
            }
            return res;
        }

        public static string GetUserName(string userNumber)
        {
            string res = string.Empty;
            if (userNumber == "0")
            {
                res = "الإدارة";
            }
            else
            {
                res = "العميل";
            }
            return res;
        }

      
    }
}

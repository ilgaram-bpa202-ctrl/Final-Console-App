using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Console_App
{
    public static class StudentControl
    {
        public static bool IsNormal(this string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            if (name.Contains(" ")) return false;
            if (name.Length<3) return false;
            if (!char.IsUpper(name[0])) return false;
            return true;
        }
        public static bool IsNormalClass(this string name) 
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            
            if (name.Length != 5)
                return false;
            
            if (!char.IsUpper(name[0]) || !char.IsUpper(name[1]))
                return false;
            
            if (!char.IsDigit(name[2]) || !char.IsDigit(name[3]) || !char.IsDigit(name[4]))
                return false;

            return true;
        } 
    }
}

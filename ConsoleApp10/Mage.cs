using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class Mage: Character
    {
        public override void Attack()
        {
            Console.WriteLine("Mage attacks via mana");
        }
    }
}

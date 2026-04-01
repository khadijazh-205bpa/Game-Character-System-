using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp10
{
    public class Character
    {
        private string name;
        private int health;
        private int mana;
        private int level;


        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("ölüb artiq");
                    health = 0;
                }
                else
                {
                    health = value;
                }
            }
        }
        public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                    mana = 0;

                else

                    mana = value; }
        }
        }
       public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public virtual void Attack()
        {
            if (Health <= 0)
            {
                Console.WriteLine("Character ölüdür, attack edə bilməz");
                return;
            }
            Console.WriteLine("Character attack edir");
        }
    }

}

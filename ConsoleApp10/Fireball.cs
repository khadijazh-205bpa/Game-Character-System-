using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class Fireball : Skill
    {
        public override void UseSkill(Character character)
        {
            character.Health = character.Health - 20;
            Console.WriteLine("Fireball ist olundu , düşmənin canı azaldı");
        }
    }
}

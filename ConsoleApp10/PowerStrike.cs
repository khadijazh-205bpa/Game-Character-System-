using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class PowerStrike : Skill
    {
        public override void UseSkill(Character character)
        {
            character.Health = character.Health - 35;
            Console.WriteLine("PowerStrike istifadə olundu güclü zərbə vuruldu");
        }
    }
    
    
}

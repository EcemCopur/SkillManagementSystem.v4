using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SkillManagementSystem.Models
{
    public class TrainingSkill // Represents a skill that is targeted or improved by a training program
    {
        public int TrainingId { get; set; }
        public int SkillId { get; set; }
        public int TargetLevel { get; set; }

        [JsonIgnore]
        public Training Training { get; set; }

        [JsonIgnore]
        public Skill Skill { get; set; }
    }
}

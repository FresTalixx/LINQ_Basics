using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ;
class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public List<Skill> Skills { get; set; }

    public override string ToString()
    {
        return FirstName + " " + LastName;
    }
}
class Skill
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
}


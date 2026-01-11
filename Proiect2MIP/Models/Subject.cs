using System;
using System.Collections.Generic;
using System.Text;
using SQLite; 

namespace Proiect2MIP.Models;

public class Subject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; }

    
    public string Color { get; set; }
}
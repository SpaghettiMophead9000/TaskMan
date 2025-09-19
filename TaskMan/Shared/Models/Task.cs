using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic.CompilerServices;

namespace TaskMan.Shared.Models;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public Status Status { get; set; }
    public DateTime DueDate { get; set; }

}
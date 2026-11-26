using System;
using System.Collections.Generic;

enum ProjectStatus
{
    Draft,
    InProgress,
    Closed
}

enum TaskStatus
{
    Assigned,
    InProgress,
    Review,
    Completed
}

class Person
{
    public string Name { get; }

    public Person(string name)
    {
        Name = name;
    }
}

class Report
{
    public string Text { get; private set; } = "";
    public DateTime CompletedAt { get; private set; }
    public Person Author { get; }

    public Report(Person author, string text)
    {
        Author = author;
        Update(text);
    }

    public void Update(string text)
    {
        Text = text;
        CompletedAt = DateTime.Now;
    }
}

class ProjectTask
{
    private Project project;

    public string Description { get; }
    public DateTime Deadline { get; }
    public Person Initiator { get; }
    public Person? Assignee { get; private set; }
    public TaskStatus Status { get; private set; } = TaskStatus.Assigned;
    public Report? TaskReport { get; private set; }

    public ProjectTask(Project project, string description, DateTime deadline,
        Person initiator, Person assignee)
    {
        this.project = project;
        Description = description;
        Deadline = deadline;
        Initiator = initiator;
        Assignee = assignee;
    }

    private bool CanRespond(Person person)
    {
        return project.Status == ProjectStatus.InProgress
            && Status == TaskStatus.Assigned
            && Assignee == person;
    }

    public bool Accept(Person person)
    {
        if (!CanRespond(person))
        {
            return false;
        }

        Status = TaskStatus.InProgress;
        return true;
    }

    public bool DelegateTo(Person person, Person newAssignee)
    {
        if (!CanRespond(person) || person == newAssignee)
        {
            return false;
        }

        Assignee = newAssignee;
        Status = TaskStatus.Assigned;
        return true;
    }

    public bool Reject(Person person)
    {
        if (!CanRespond(person))
        {
            return false;
        }

        Assignee = null;
        return true;
    }

    public bool Reassign(Person person, Person newAssignee)
    {
        if (project.Status != ProjectStatus.InProgress
            || person != Initiator || Status != TaskStatus.Assigned
            || Assignee != null)
        {
            return false;
        }

        Assignee = newAssignee;
        return true;
    }

    public bool SubmitReport(Person person, string text)
    {
        if (project.Status != ProjectStatus.InProgress
            || Status != TaskStatus.InProgress || person != Assignee)
        {
            return false;
        }

        if (TaskReport == null)
        {
            TaskReport = new Report(person, text);
        }
        else
        {
            TaskReport.Update(text);
        }

        Status = TaskStatus.Review;
        return true;
    }

    public bool ReviewReport(Person person, bool approve)
    {
        if (project.Status != ProjectStatus.InProgress
            || Status != TaskStatus.Review || person != Initiator)
        {
            return false;
        }

        if (approve)
        {
            Status = TaskStatus.Completed;
        }
        else
        {
            Status = TaskStatus.InProgress;
        }

        return true;
    }
}

class Project
{
    private List<ProjectTask> tasks = new List<ProjectTask>();

    public string Description { get; }
    public DateTime Deadline { get; }
    public Person Customer { get; }
    public Person Leader { get; }
    public ProjectStatus Status { get; private set; } = ProjectStatus.Draft;

    public Project(string description, DateTime deadline, Person customer, Person leader)
    {
        Description = description;
        Deadline = deadline;
        Customer = customer;
        Leader = leader;
    }

    public ProjectTask? AddTask(Person person, string description,
        DateTime deadline, Person assignee)
    {
        if (Status != ProjectStatus.Draft || person != Leader)
        {
            return null;
        }

        ProjectTask task = new ProjectTask(this, description, deadline, person, assignee);
        tasks.Add(task);
        return task;
    }

    public bool RemoveRejectedTask(Person person, ProjectTask task)
    {
        if (Status != ProjectStatus.InProgress || person != task.Initiator
            || task.Status != TaskStatus.Assigned || task.Assignee != null)
        {
            return false;
        }

        return tasks.Remove(task);
    }

    public void Start()
    {
        if (Status == ProjectStatus.Draft && tasks.Count > 0)
        {
            Status = ProjectStatus.InProgress;
        }
    }

    public bool Close()
    {
        if (Status != ProjectStatus.InProgress || tasks.Count == 0)
        {
            return false;
        }

        foreach (ProjectTask task in tasks)
        {
            if (task.Status != TaskStatus.Completed)
            {
                return false;
            }
        }

        Status = ProjectStatus.Closed;
        return true;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Проект 8. Менеджер задач.");
        Console.WriteLine("Учебный сценарий задан в коде. Ввод не требуется.");
        Console.WriteLine();

        Person[] team =
        {
            new Person("Анна"),
            new Person("Борис"),
            new Person("Вера"),
            new Person("Глеб"),
            new Person("Дина"),
            new Person("Егор"),
            new Person("Жанна"),
            new Person("Илья"),
            new Person("Кира"),
            new Person("Лев")
        };

        string[] descriptions =
        {
            "Подготовить план", "Собрать требования", "Нарисовать макет",
            "Создать главную страницу", "Настроить хранение данных",
            "Сделать форму входа", "Проверить форму", "Написать инструкцию",
            "Проверить доступность", "Подготовить показ"
        };

        Person leader = team[0];
        Person customer = new Person("Ольга");

        Project project = new Project(
            "Сайт для студенческого клуба", DateTime.Today.AddDays(14), customer, leader);

        Console.WriteLine($"Проект: {project.Description}");
        Console.WriteLine($"Заказчик: {project.Customer.Name}. Тимлид: {project.Leader.Name}.");
        Console.WriteLine($"Срок проекта: {project.Deadline:dd.MM.yyyy}.");
        Console.WriteLine("Статус: Проект.");
        Console.WriteLine();

        List<ProjectTask> tasks = new List<ProjectTask>();

        for (int i = 0; i < team.Length; i++)
        {
            ProjectTask? task = project.AddTask(
                leader, descriptions[i], DateTime.Today.AddDays(i + 2), team[i]);

            if (task == null)
            {
                Console.WriteLine("Не удалось назначить задачу.");
                return;
            }

            tasks.Add(task);
            Console.WriteLine($"{team[i].Name}: «{task.Description}», срок {task.Deadline:dd.MM.yyyy}.");
        }

        // Дополнительная задача нужна для демонстрации удаления после отказа.
        ProjectTask? extra = project.AddTask(
            leader, "Сделать запасной макет", DateTime.Today.AddDays(5), team[4]);

        project.Start();
        Console.WriteLine();
        Console.WriteLine("Статус проекта: Исполнение.");

        if (!project.Close())
        {
            Console.WriteLine("Закрыть проект пока нельзя: есть незавершённые задачи.");
        }

        if (tasks[1].DelegateTo(team[1], team[2]))
        {
            Console.WriteLine("Борис делегировал сбор требований Вере.");
        }

        if (tasks[2].Reject(team[2]))
        {
            Console.WriteLine("Вера отказалась от макета. У задачи больше нет исполнителя.");

            if (tasks[2].Reassign(leader, team[1]))
            {
                Console.WriteLine("Анна повторно назначила макет Борису.");
            }
        }

        if (extra != null && extra.Reject(team[4])
            && project.RemoveRejectedTask(leader, extra))
        {
            Console.WriteLine("Дина отказалась от запасного макета. Анна удалила задачу.");
        }

        Console.WriteLine();
        Console.WriteLine("Выполнение задач и проверка отчётов:");

        for (int i = 0; i < tasks.Count; i++)
        {
            ProjectTask task = tasks[i];
            Person? assignee = task.Assignee;

            if (assignee == null || !task.Accept(assignee))
            {
                Console.WriteLine($"Не удалось взять в работу: {task.Description}.");
                return;
            }

            if (!task.SubmitReport(assignee, $"Выполнено: {task.Description}."))
            {
                Console.WriteLine("Не удалось отправить отчёт.");
                return;
            }

            if (i == 0)
            {
                if (!task.ReviewReport(leader, false)
                    || !task.SubmitReport(assignee, "План уточнён. Указаны этапы и сроки."))
                {
                    Console.WriteLine("Не удалось отправить исправленный отчёт.");
                    return;
                }

                Console.WriteLine("Отчёт по плану вернули. Исполнитель дополнил его и отправил снова.");
            }

            if (!task.ReviewReport(leader, true))
            {
                Console.WriteLine("Не удалось утвердить отчёт.");
                return;
            }

            Console.WriteLine($"Выполнена: «{task.Description}» — {assignee.Name}.");
        }

        Report? firstReport = tasks[0].TaskReport;

        if (firstReport != null)
        {
            Console.WriteLine();
            Console.WriteLine($"Пример отчёта: {firstReport.Text}");
            Console.WriteLine($"Исполнитель: {firstReport.Author.Name}.");
            Console.WriteLine($"Дата выполнения: {firstReport.CompletedAt:dd.MM.yyyy HH:mm}.");
        }

        if (project.Close())
        {
            Console.WriteLine($"Выполнено задач: {tasks.Count}. Статус проекта: Закрыт.");
        }
    }
}
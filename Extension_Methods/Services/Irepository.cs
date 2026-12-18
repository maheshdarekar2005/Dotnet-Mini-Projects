internal interface Irepository
{
    List<Employee > display();
    void Add(Employee e);
    void remove(int id);
    Employee Getemp(int Id);
    List<Employee> Getemp(string Name);
    void update(int id,string name);
}

with Salaries as (
     select name, salary, departmentId, dense_rank() over(partition by departmentId order by salary desc) as position
  from Employee 
)
select Department.name as Department, Salaries.name as Employee, Salaries.salary 
  from Salaries 
  join Department 
    on Salaries.departmentId = Department.id
 where position < 4

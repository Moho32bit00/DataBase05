//Use Hospital;
//Go
//--Joining Qs 1 - 20
//------------------------------------------------------ -
//select P.Name'Patients Name' , W.Name'Wards Name '
//From Patients as P
//inner Join wards W on W.Id = P.WardId; --1
//Go
//------------------------------------------------------ -
//select P.Name'Patients Name'  , D.DrugCode'Drug Code '
//From Patients as P 
//inner Join DrugAdministrations D on D.PatientId = P.Id ; --2
//Go
//------------------------------------------------------ -
//select P.Name'Patients Name' , C.Name'Consultants Name '
//from Patients as P
//inner Join PatientExaminations PA on PA.PatientId = P.Id 
//inner join Consultants C on C.Id = PA.ConsultantId; --3
//Go
//------------------------------------------------------ -
//select P.Name 'Patients Name' , W.Name'Wards Name '
//From Patients as P
//Left Join wards W on W.Id = P.WardId; --4
//Go
//------------------------------------------------------ -
//select  W.Name'Wards Name ',P.Name 'Patients Name'
//From Patients as P
//Right Join wards W on W.Id = P.WardId ; --5
//Go
//------------------------------------------------------ -
//select C.Name 'Consultants Name ', P.Name'Patients Name'
//From Consultants as C
//Left Join PatientExaminations DE on DE.ConsultantId = C.Id
//inner Join Patients P on P.Id = DE.PatientId ; --6
//Go
//------------------------------------------------------ -
//select  W.Name'Wards Name ',P.Name 'Patients Name'
//From wards as W
//left Join Patients P on P.WardId = W.Id ; --7
//Go
//------------------------------------------------------ -
//select C.Name'Consultants Name ' , P.Name'Patients Name'
//From Consultants as C
//Left Join PatientConsultantAssignments PC on PC.ConsultantId = C.Id
//inner Join Patients P on P.Id = PC.PatientId ; --8
//Go
//------------------------------------------------------ -
//select P.name'Patients Name' , W.Name'Wards Name '
//from patients as P
//full join Wards W on W.Id = P.WardId ; --9
//Go
//------------------------------------------------------ -
//Select C.Name 'Consultants Name ', P.Name 'Patients Name'
//From Consultants as C 
//Full Join PatientConsultantAssignments PC on PC.ConsultantId =C.Id 
//Full Join Patients P on P.Id = PC.PatientId ; --10
//Go
//------------------------------------------------------ -
//Select employees.Name'Nurses Name' , managers.Name'Manager Name'
//from Nurses as employees
//left join Nurses as managers on managers.Number = employees.ManagerId ; --11
//Go
//------------------------------------------------------ -
//Select employee.Name'Nurses Name' , managers.Name'Manager Name'
//From Nurses as employee 
//inner join Nurses as managers on managers.Number  = employee.ManagerId ; --12
//Go
//------------------------------------------------------ -
//Select  managers.Name'Manager Name', employees.Name'Nurses Name'
//from Nurses as employees
//right join Nurses as managers on managers.Number = employees.ManagerId ; --13
//Go
//------------------------------------------------------ -
//select P.Name 'Patients Name', C.Name 'Consultants Name '
//from Patients P
//cross
//join Consultants C ; --14
//Go
//------------------------------------------------------ -
//select W.Name'Wards Name ' , C.Name 'Consultants Name '
//from Wards W
//cross
//join Consultants C ; --15
//Go
//------------------------------------------------------ -
//select P.Name'Patients Name'  , C.Name'Consultants Name ' , W.Name'Wards Name '
//from Patients as P
//inner Join PatientExaminations Pe on Pe.PatientId = P.Id 
//inner join Consultants C on C.Id = Pe.ConsultantId 
//inner join Wards W on W.Id = P.Id; --16
//Go
//------------------------------------------------------ -
//select P.Name 'Patients Name', N.Name 'Nurses Name' , D.Code'Drug Code '
//from Patients as P
//inner Join DrugAdministrations DA on DA.PatientId = P.Id
//inner join Nurses N  on N.Number = DA.NurseId
//inner join Drugs D on D.Code = DA.DrugCode ; --17
//Go
//------------------------------------------------------ -
//select P.Name'Patients Name' , N.Name'Nurses Name'  , W.Name 'Wards Name ', D.Dosage'Drug Dosage'
//from Patients as P
//inner Join DrugAdministrations DA on DA.PatientId = P.Id
//inner join Nurses N  on N.Number = DA.NurseId
//inner join Wards W on W.Id = P.Id
//inner join Drugs D on D.Code = DA.DrugCode ; --18
//Go
//------------------------------------------------------ -
//select P.Name 'Patients Name' , C.Name'Consultants Name ' , W.Name'Wards Name '
//from Patients as P
//inner Join PatientExaminations Pe on Pe.PatientId = P.Id 
//inner join Consultants C on C.Id = Pe.ConsultantId 
//inner join Wards W on W.Id = P.Id; --19
//Go
//--isn't that the same q as number 16 ??
//-------------------------------------------------------
//select P.Name'Patients Name' , N.Name  'Nurses Name', DA_2.DrugCode'Drug Code ' , DA_2.Dosage 'Drug Dosage', DA_2.DATE 'Date' , DA_2.Time 'Time'
//from Patients as P 
//inner Join DrugAdministrations DA on DA.PatientId = P.Id
//inner join Nurses N  on N.Number = DA.NurseId
//inner join DrugAdministrations as DA_2 on DA_2.PatientId = DA.PatientId ; --20
//Go
//------------------------------------------------------ -
//select * , 
//	ROW_NUMBER() over(order by  salary desc) as 'RN'
//from Consultants;
//Go--21


//select *,
//	ROW_NUMBER() over(order by salary) as 'RN'
//from Consultants;
//Go--22


//select *,
//	ROW_NUMBER() over(order by salary desc, Name) as 'RN'
//from Consultants;
//Go--23

//------------------------------------------------ 
//select * , 
//	RANK() over(order by  salary desc) as 'RA'
//from Consultants;
//Go--24

//select * , 
//	RANK() over(order by  salary) as 'RA'
//from Consultants;
//Go--25

//select * , 
//	RANK() over(order by  salary) as 'RA'
//from Consultants
//order by Salary desc ;
//Go--26

//------------------------------------------------ -
//select * , 
//	DENSE_RANK() over(order by  salary desc) as 'DR'
//from Consultants;
//Go--27

//select * , 
//	DENSE_RANK() over(order by  salary) as 'DR'
//from Consultants
//order by Salary desc ;
//Go--28

//------------------------------------------------ -
//select * , 
//	RANK() over(order by  salary) as 'RA',
//	DENSE_RANK() over(order by  salary desc) as 'DR'
//from Consultants;
//Go
//-- they both allows ties but dense rank
//--doesn't allow gaps unlike rank .
//--29

//-------------------------------------------------
//select * , 
//	NTILE(2) over(order by  salary desc) as 'NT'
//from Consultants;
//Go--30

//select * , 
//	NTILE(3) over(order by  salary) as 'NT'
//from Consultants;
//Go--31

//select * , 
//	NTILE(4) over(order by  salary desc) as 'NT'
//from Consultants; --
//Go--32

//------------------------------------------------ -

//select * , 
//	RANK() over(partition by ServesInWardId order by  salary desc) as 'RA'
//from Nurses;
//Go--33

//select * , 
//	ROW_NUMBER() over(partition by ServesInWardId order by  salary desc) as 'RN'
//from Nurses;
//Go--34

//select * , 
//	Dense_rAnk() over(partition by ServesInWardId order by  salary desc) as 'DR'
//from Nurses;
//Go--35

//select * , 
//	NTILE(2) over(partition by ServesInWardId order by  salary desc) as 'NT'
//from Nurses;
//Go--36

//------------------------------------------------ -


select N.name , W.Name , 
	RANK() over(partition by ServesInWardId order by  salary desc) as 'RA'
from Nurses as N
inner join Wards W on w.Id = N.ServesInWardId;
Go--37

select P.name 'Patient Name', W.Name'Ward Name' , C.Name 'Consultant Name',
    RANK( ) over( order by  C.salary desc)as 'RA'
from Patients as P 
inner join PatientExaminations PE on PE.PatientId = P.Id 
inner join Consultants C on C.Id = PE.ConsultantId 
inner join Wards W on W.Id = P.WardId ;
Go--38

select P.name 'Patient Name' , N.Name ' Nurse Name' , D.Dosage 'Drug Dosage' ,
    RANK( ) over(partition by ServesInWardId order by  salary desc)as 'RA'
from Patients as P 
inner join DrugAdministrations DA on DA.PatientId = P.Id
inner join Nurses N on N.Number = DA.NurseId 
inner join Drugs D on D.Code = DA.DrugCode ;
Go--39
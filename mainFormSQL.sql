select a.registrydate, dbo.udf_GetFullName(a.FK_emdPatients) as ptName,
b.infname, dbo.udf_GetRelationship(b.infrelationship) as infrelation, 
(select bedno from vwReportInpatientMstrList where PK_psPatRegisters = a.PK_psPatRegisters)crntbedno, 
dbo.udf_GetNurseStation(b.FK_mscNrstation) as nrStation, dbo.udf_GetAttendingDoctors(a.PK_psPatRegisters) as dctrs,
a.PK_psPatRegisters, d.lastname, d.firstname, d.middlename, d.birthdate, a.hospno
from psPatRegisters as a
left join psAdmissions as b on a.PK_psPatRegisters = b.FK_psPatRegisters
left join psPersonaldata as d on a.FK_emdPatients = d.PK_psPersonalData
where a.pattrantype = 'I' and a.registrystatus = 'A'
order by a.registrydate desc
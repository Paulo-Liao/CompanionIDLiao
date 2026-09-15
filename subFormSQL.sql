select dbo.udf_GetFullName(a.FK_emdPatients) as ptName,
(select bedno from vwReportInpatientMstrList where PK_psPatRegisters = a.PK_psPatRegisters)crntbedno, 
b.infname, dbo.udf_GetRelationship(b.infrelationship) as infrelation, 
dbo.udf_GetNurseStation(b.FK_mscNrstation) as nrStation, 
dbo.udf_GetAttendingDoctors(a.PK_psPatRegisters) as dctrs, 
a.registrydate, d.birthdate
from psPatRegisters as a 
left join psAdmissions as b on a.PK_psPatRegisters = b.FK_psPatRegisters
left join psPersonaldata as d on a.FK_emdPatients = d.PK_psPersonalData
where a.pattrantype = 'I' and a.registrystatus = 'A' and a.PK_psPatRegisters = 1118483
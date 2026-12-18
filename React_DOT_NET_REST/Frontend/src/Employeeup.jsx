import React from 'react';
import { useParams } from 'react-router-dom';
import { PageHead, BackLink, ErrorBox, Skeleton, useEmployee } from './ui.jsx';
import EmployeeForm from './EmployeeForm.jsx';
export function Employeeup(){const {id}=useParams();const {data,loading,error,retry}=useEmployee(id);return <><BackLink/><PageHead kicker="DIRECTORY / EDIT RECORD" title="Edit employee" subtitle="Update the employee record using your existing PUT endpoint."/>{loading?<Skeleton/>:error?<ErrorBox error={error} retry={retry}/>:<EmployeeForm key={id} id={id} initial={data}/>}</>;}
export default Employeeup;

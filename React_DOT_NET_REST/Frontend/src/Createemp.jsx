import React from 'react';
import { PageHead, BackLink } from './ui.jsx';
import EmployeeForm from './EmployeeForm.jsx';
export default function Createemp(){return <><BackLink/><PageHead kicker="DIRECTORY / NEW RECORD" title="Add employee" subtitle="Create a new employee and assign them to a department."/><EmployeeForm/></>;}

import React from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import App from './App.jsx';
import Home from './Home.jsx';
import Listemployee from './Listemployee.jsx';
import Employee from './Employee.jsx';
import Createemp from './Createemp.jsx';
import Employeeup from './Employeeup.jsx';
import { Employeedel } from './Employeedel.jsx';
import Contactus from './Contactus.jsx';
import Nopage from './Nopage.jsx';
import { Departments } from './Home.jsx';
import './index.css';
import './App.css';
import './Horizon.css';
createRoot(document.getElementById('root')).render(
  <React.StrictMode><BrowserRouter><Routes><Route path="/" element={<App/>}>
    <Route index element={<Home/>}/><Route path="home" element={<Home/>}/>
    <Route path="Listemployee" element={<Listemployee/>}/><Route path="departments" element={<Departments/>}/>
    <Route path="create" element={<Createemp/>}/><Route path="emp/:id" element={<Employee/>}/>
    <Route path="empup/:id" element={<Employeeup/>}/><Route path="empdel/:id" element={<Employeedel/>}/>
    <Route path="contactus" element={<Contactus/>}/><Route path="*" element={<Nopage/>}/>
  </Route></Routes></BrowserRouter></React.StrictMode>
);

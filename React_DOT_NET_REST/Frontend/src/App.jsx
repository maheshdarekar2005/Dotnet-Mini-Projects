import React, { createContext, useContext, useEffect, useRef, useState, useCallback } from 'react';
import { NavLink, Link, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { api, API_BASE, deptName } from './api.js';
import { Icon, Modal, Avatar } from './ui.jsx';
import { Appearance, MotionEffects, loadAppearance, useAppearance } from './MotionStudio.jsx';
const Workspace = createContext(null);
export const useWorkspace = () => useContext(Workspace);
const links = [{to:'/',icon:'dashboard',label:'Overview'},{to:'/Listemployee',icon:'users',label:'Employees'},{to:'/departments',icon:'building',label:'Departments'},{to:'/create',icon:'plus',label:'Add employee'}];
export default function App() {
  const [employees,setEmployees]=useState([]), [departments,setDepartments]=useState([]), [loading,setLoading]=useState(true), [error,setError]=useState(null), [deptError,setDeptError]=useState(null), [updated,setUpdated]=useState(null);
  const [settings,setSettings]=useState(loadAppearance), [studio,setStudio]=useState(false), [sidebar,setSidebar]=useState(false), [searchOpen,setSearchOpen]=useState(false), [query,setQuery]=useState(''), [toasts,setToasts]=useState([]), [activity,setActivity]=useState([]);
  const location=useLocation(), navigate=useNavigate(), requestRef=useRef(null), toastTimers=useRef(new Set()), toastId=useRef(0);
  const refresh=useCallback(async()=>{
    requestRef.current?.abort(); const controller=new AbortController();requestRef.current=controller;setLoading(true);setError(null);setDeptError(null);
    const [emps,depts]=await Promise.allSettled([api.employees(controller.signal),api.departments(controller.signal)]);
    if(controller.signal.aborted)return;
    if(emps.status==='fulfilled'){setEmployees(emps.value);setUpdated(new Date());}else setError(emps.reason);
    if(depts.status==='fulfilled')setDepartments(depts.value);else setDeptError(depts.reason);
    setLoading(false);
  },[]);
  useEffect(()=>{refresh();return()=>requestRef.current?.abort();},[refresh]);
  useAppearance(settings);
  useEffect(()=>{setSidebar(false);setSearchOpen(false);setStudio(false);window.scrollTo(0,0);},[location.pathname]);
  useEffect(()=>{const listener=e=>{if((e.ctrlKey||e.metaKey)&&e.key.toLowerCase()==='j'){e.preventDefault();setSearchOpen(false);setStudio(x=>!x);return;}if((e.ctrlKey||e.metaKey)&&e.key.toLowerCase()==='k'){e.preventDefault();setStudio(false);setSearchOpen(x=>!x);setQuery('');}};window.addEventListener('keydown',listener);return()=>window.removeEventListener('keydown',listener);},[]);
  useEffect(()=>()=>toastTimers.current.forEach(clearTimeout),[]);
  const notify=useCallback((message,type='success')=>{const id=++toastId.current;setToasts(prev=>[...prev.slice(-3),{id,message,type}]);const timer=setTimeout(()=>{setToasts(prev=>prev.filter(t=>t.id!==id));toastTimers.current.delete(timer);},6000);toastTimers.current.add(timer);},[]);
  const record=useCallback((message,type='edit')=>setActivity(prev=>[{message,type,time:new Date(),id:Date.now()+Math.random()},...prev].slice(0,8)),[]);
  const ctx={employees,departments,loading,error,deptError,updated,refresh,notify,record,activity};
  const results=query.trim()?employees.filter(e=>`${e.name} ${e.email} ${e.employeeId} ${deptName(e,departments)}`.toLowerCase().includes(query.trim().toLowerCase())).slice(0,7):[];
  const current=location.pathname.toLowerCase();const page=current.includes('empup/')?'Edit employee':current.includes('empdel/')?'Delete employee':current.includes('/emp/')?'Employee profile':current.includes('listemployee')?'Employee directory':current.includes('departments')?'Departments':current.includes('create')?'Add employee':current.includes('contactus')?'Help & API':'Overview';
  return <Workspace.Provider value={ctx}><div className="app-shell"><MotionEffects settings={settings}/>
    {sidebar&&<button className="sidebar-overlay" onClick={()=>setSidebar(false)} aria-label="Close navigation"/>}
    <aside className={`sidebar ${sidebar?'open':''}`}>
      <Link to="/" className="brand"><span className="brand-mark"><Icon name="logo" size={26}/></span><span>Employee<span className="brand-accent">Hub</span><small>HORIZON / REACT</small></span></Link>
      <div className="workspace-label">WORKSPACE</div>
      <nav className="nav-list" aria-label="Main navigation">{links.map(l=><NavLink key={l.to} to={l.to} end={l.to==='/'} className={({isActive})=>`nav-item ${isActive?'active':''}`}><Icon name={l.icon}/><span>{l.label}</span>{l.to==='/Listemployee'&&!loading&&!error&&<small>{employees.length}</small>}</NavLink>)}</nav>
      <div className="workspace-label support-label">RESOURCES</div><nav className="nav-list"><NavLink to="/contactus" className={({isActive})=>`nav-item ${isActive?'active':''}`}><Icon name="help"/><span>Help & API</span></NavLink></nav>
      <div className="sidebar-bottom"><div className="connection"><span className={`status-dot ${loading?'pending':error||deptError?'offline':''}`}/><div><strong>{loading?'Connecting…':error||deptError?'API degraded':'API connected'}</strong><small>ASP.NET Core · MySQL</small></div><button className="icon-btn" aria-label="Refresh API" title="Refresh API" onClick={refresh}><Icon name="refresh" size={17}/></button></div><div className="sidebar-foot">HORIZON <span>V11 / REACT</span></div></div>
    </aside>
    <div className="main-shell"><header className="topbar"><div className="breadcrumb"><button className="icon-btn mobile-menu" onClick={()=>setSidebar(true)} aria-label="Open navigation"><Icon name="menu"/></button><span>Workspace</span><Icon name="chevron" size={15}/><strong>{page}</strong></div><div className="top-actions"><button className="search-trigger" onClick={()=>{setQuery('');setSearchOpen(true);}}><Icon name="search" size={18}/><span>Find anything...</span><kbd>Ctrl K</kbd></button><button className="icon-btn theme-btn" title="Appearance and motion studio (Ctrl+J)" aria-label="Appearance and motion studio" onClick={()=>setStudio(true)}><Icon name="sun"/></button><span className="top-divider"/><div className="admin"><Avatar name="Workspace Admin" id={0}/><span><strong>Workspace</strong><small>Local admin UI</small></span></div></div></header>
    <main className="content" key={location.pathname}><Outlet/></main><footer className="footer"><span>EmployeeHub Horizon · Employee management</span><span>{API_BASE}</span></footer></div>
    {studio&&<Appearance settings={settings} setSettings={setSettings} onClose={()=>setStudio(false)}/>}
    {searchOpen&&<Modal title="Quick search" onClose={()=>setSearchOpen(false)}><div className="search-field"><Icon name="search"/><input autoFocus placeholder="Search people, email, department or ID" value={query} onChange={e=>setQuery(e.target.value)}/></div><div className="command-results">{query.trim()?results.length?results.map(e=><button className="command-row" key={e.employeeId} onClick={()=>{navigate(`/emp/${e.employeeId}`);setSearchOpen(false);}}><Avatar name={e.name} id={e.employeeId}/><span><strong>{e.name||'Unnamed employee'}</strong><small>{e.email} · {deptName(e,departments)}</small></span><Icon name="arrow" size={17}/></button>):<p className="muted">No matching employees.</p>:links.map(l=><button key={l.to} className="command-row" onClick={()=>{navigate(l.to);setSearchOpen(false);}}><Icon name={l.icon}/><span>{l.label}</span><Icon name="arrow" size={17}/></button>)}</div><small className="muted">Esc to close · Search uses loaded employee data</small></Modal>}
    <div className="toast-stack" aria-live="polite">{toasts.map(t=><div key={t.id} className={`toast ${t.type}`}><Icon name={t.type==='success'?'check':'alert'}/><span>{t.message}</span><button className="icon-btn" aria-label="Dismiss notification" onClick={()=>setToasts(prev=>prev.filter(x=>x.id!==t.id))}><Icon name="close" size={17}/></button></div>)}</div>
  </div></Workspace.Provider>;
}

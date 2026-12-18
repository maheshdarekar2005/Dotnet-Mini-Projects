import React from 'react';
import { Link } from 'react-router-dom';
import { Empty } from './ui.jsx';
export default function Nopage(){return <div className="panel not-found"><span className="big-number">404</span><Empty title="This page took a detour" text="The page you requested does not exist." action={<Link className="btn primary" to="/">Back to overview</Link>}/></div>;}

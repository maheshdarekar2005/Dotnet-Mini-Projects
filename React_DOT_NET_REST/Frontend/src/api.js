// Existing ASP.NET Core API contract; no new endpoints are required.
export const API_BASE = (import.meta.env.VITE_API_URL || 'http://localhost:5192').replace(/\/+$/, '');
export class ApiError extends Error {
  constructor(message, status) { super(message); this.status = status; }
}
async function request(path, { method = 'GET', body, signal } = {}) {
  let response;
  try {
    response = await fetch(`${API_BASE}/employee/${path}`, {
      method, signal, ...(method === 'GET' ? { cache: 'no-store' } : {}), headers: { Accept: 'application/json', ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}) },
      ...(body !== undefined ? { body: JSON.stringify(body) } : {})
    });
  } catch (error) {
    if (error.name === 'AbortError') throw error;
    throw new ApiError(`Cannot reach ${API_BASE}. Check that the .NET API is running, its port, HTTPS and CORS.`, 0);
  }
  const raw = await response.text();
  let data = null;
  if (raw) { try { data = JSON.parse(raw); } catch { data = raw; } }
  if (!response.ok) {
    const details = data?.errors ? Object.values(data.errors).flat().join(' ') : data?.detail || data?.message || data?.title || (typeof data === 'string' ? data.slice(0, 240) : 'Request failed');
    throw new ApiError(`HTTP ${response.status}: ${details}`, response.status);
  }
  return { data, status: response.status };
}
function normalizeDepartment(d) { return { departmentId: d.departmentId ?? d.DepartmentId, name: d.name ?? d.Name ?? d.departmentName ?? d.DepartmentName ?? '' }; }
function normalizeEmployee(e) {
  if (!e || typeof e !== 'object' || Array.isArray(e)) throw new ApiError('Invalid employee response from API.');
  const department = e.department ?? e.Department;
  const result = { employeeId: e.employeeId ?? e.EmployeeId, name: e.name ?? e.Name ?? '', email: e.email ?? e.Email ?? '', departmentId: e.departmentId ?? e.DepartmentId ?? department?.departmentId ?? department?.DepartmentId ?? null, department: department ? normalizeDepartment(department) : null };
  if (!Number.isInteger(Number(result.employeeId)) || Number(result.employeeId) <= 0) throw new ApiError('Employee response is missing a valid employeeId.');
  return result;
}
function array(data, normalize) {
  if (!Array.isArray(data)) throw new ApiError('Expected an array from the API.');
  return data.map(normalize);
}
export const api = {
  employees: async signal => array((await request('getall', { signal })).data, normalizeEmployee),
  departments: async signal => array((await request('getdept', { signal })).data, normalizeDepartment),
  employee: async (id, signal) => {
    const { data } = await request(`getbyid/${encodeURIComponent(id)}`, { signal });
    if (data == null) throw new ApiError('Employee not found.', 404);
    return normalizeEmployee(data);
  },
  create: async body => normalizeEmployee((await request('add', { method: 'POST', body })).data),
  update: async (id, body) => request(`update/${encodeURIComponent(id)}`, { method: 'PUT', body }),
  delete: async id => request(`delete/${encodeURIComponent(id)}`, { method: 'DELETE' })
};
export function employeePayload(form, id) {
  return { ...(id !== undefined ? { employeeId: Number(id) } : {}), name: form.name.trim(), email: form.email.trim(), departmentId: form.departmentId === '' || form.departmentId == null ? null : Number(form.departmentId) };
}
export function matchesEmployee(employee, payload) {
  return employee.name === payload.name && employee.email === payload.email && (employee.departmentId == null ? null : Number(employee.departmentId)) === payload.departmentId;
}
export function deptName(employee, departments) {
  return employee.department?.name || departments.find(d => String(d.departmentId) === String(employee.departmentId))?.name || (employee.departmentId == null ? 'Unassigned' : `Department #${employee.departmentId}`);
}

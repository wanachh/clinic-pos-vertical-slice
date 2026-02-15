'use client'
import { useState, useEffect } from 'react';

export default function Home() {
  const [patients, setPatients] = useState([]);
  const [branches, setBranches] = useState([]);
  const [selectedBranch, setSelectedBranch] = useState('');
  const [error, setError] = useState('');

  //Admin ID from terminal when run backend
  const authHeader = { 
    "X-User-Id": "cbdce1b3-48d9-40d8-bb2f-be3874b56328", 
    "Content-Type": "application/json" 
  };

  useEffect(() => {
    fetch('http://localhost:5234/api/branches', { headers: authHeader })
      .then(res => res.ok ? res.json() : [])
      .then(setBranches)
      .catch(() => setError('Backend unreachable'));
  }, []);

  useEffect(() => {
    fetchPatients();
  }, [selectedBranch]);

  const fetchPatients = () => {
    const url = `http://localhost:5234/api/patients${selectedBranch ? `?branchId=${selectedBranch}` : ''}`;
    fetch(url, { headers: authHeader })
      .then(async res => {
        const data = await res.json();
        if (Array.isArray(data)) {
            setPatients(data);
            setError('');
        } else {
            setError(data.error || 'Unauthorized access');
        }
      })
      .catch(() => setError('Connection failed'));
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const form = e.currentTarget;
    const formData = new FormData(form);
    const payload = Object.fromEntries(formData);

    const res = await fetch('http://localhost:5234/api/patients', {
      method: 'POST',
      headers: authHeader,
      body: JSON.stringify(payload)
    });

    if (res.ok) {
      form.reset();
      fetchPatients();
    } else {
      const data = await res.json();
      setError(data.error || 'Failed to create patient');
    }
  };

  return (
    <main className="p-10 max-w-4xl mx-auto">
      <h1 className="text-3xl font-bold mb-6 text-black">Clinic POS</h1>
      
      {error && <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded mb-4">{error}</div>}

      <div className="flex justify-between items-center mb-6">
        <h2 className="text-xl font-semibold text-black">Register Patient</h2>
        
        <select 
          onChange={(e) => setSelectedBranch(e.target.value)}
          className="border p-2 rounded text-black bg-white"
        >
          <option value="">All Branches (Global View)</option>
          {branches.map((b: any) => <option key={b.id} value={b.id}>{b.name}</option>)}
        </select>
      </div>
      
      <form onSubmit={handleSubmit} className="grid grid-cols-2 gap-4 mb-10 bg-gray-50 p-6 rounded-lg border">
          <input name="FirstName" placeholder="First Name" className="border p-2 rounded text-black" required />
          <input name="LastName" placeholder="Last Name" className="border p-2 rounded text-black" required />
          <input name="Phone" placeholder="Phone Number" className="border p-2 rounded text-black" required />
          <select name="PrimaryBranchId" className="border p-2 rounded text-black bg-white">
            <option value="">Select Primary Branch</option>
            {branches.map((b: any) => <option key={b.id} value={b.id}>{b.name}</option>)}
          </select>
          <button type="submit" className="col-span-2 bg-blue-600 hover:bg-blue-700 p-3 text-white font-bold rounded transition">
            Register & Sync
          </button>
      </form>
      
      <h2 className="text-xl font-semibold mb-4 text-black">Patient Directory</h2>
      <div className="border rounded-lg overflow-hidden bg-white">
        {patients.length === 0 ? <p className="p-4 text-gray-500">No patients found in this branch/tenant.</p> : 
          patients.map((p: any) => (
            <div key={p.id} className="p-4 border-b flex justify-between items-center text-black hover:bg-gray-50">
              <span className="font-medium">{p.firstName} {p.lastName}</span>
              <span className="text-gray-500 bg-gray-100 px-3 py-1 rounded-full text-sm">{p.phone}</span>
            </div>
          ))
        }
      </div>
    </main>
  );
}
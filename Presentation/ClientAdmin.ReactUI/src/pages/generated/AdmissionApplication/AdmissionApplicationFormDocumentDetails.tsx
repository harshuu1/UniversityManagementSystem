import React, { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { useToast } from '../../../contexts/ToastContext';

export const AdmissionApplicationFormDocumentDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [documentName, setDocumentName] = useState('');
  const [file, setFile] = useState<File | null>(null);
  const [saving, setSaving] = useState(false);

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    try {
      const fd = new FormData();
      if (id) fd.append('Id', id);
      fd.append('DocumentName', documentName);
      if (file) fd.append('File', file);
      await http.post('/admissionapplicationformdocuments', fd);
      showToast('Document saved.', 'success');
      navigate('/AdmissionApplication/AdmissionApplicationFormDocumentList');
    } catch (err: any) {
      showToast(err?.message || 'Error saving document.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="card p-4" style={{ borderRadius: 'var(--liquid-card-radius, 16px)' }}>
      <h5 className="fw-bold mb-3">AdmissionApplicationForm Document</h5>
      <form onSubmit={handleSave}>
        <div className="mb-3">
          <label className="form-label">Document Name</label>
          <input className="form-control" value={documentName} onChange={(e) => setDocumentName(e.target.value)} required />
        </div>
        <div className="mb-3">
          <label className="form-label">File</label>
          <input type="file" className="form-control" onChange={(e) => setFile(e.target.files?.[0] || null)} />
        </div>
        <div className="d-flex gap-2 justify-content-end">
          <button type="button" className="btn btn-outline-secondary" onClick={() => navigate('/AdmissionApplication/AdmissionApplicationFormDocumentList')}>Cancel</button>
          <button type="submit" className="btn btn-dark" disabled={saving}>{saving ? 'Saving...' : 'Save'}</button>
        </div>
      </form>
    </div>
  );
};

export default AdmissionApplicationFormDocumentDetails;

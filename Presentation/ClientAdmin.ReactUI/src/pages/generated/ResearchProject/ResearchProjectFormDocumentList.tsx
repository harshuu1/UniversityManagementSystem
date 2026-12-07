import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { DataGrid } from '../../../components/grid/DataGrid';
import { useToast } from '../../../contexts/ToastContext';

export const ResearchProjectFormDocumentList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const load = () => {
    setLoading(true);
    http
      .get<any>('/researchprojectformdocuments')
      .then((res) => setRows(Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : []))
      .catch((err: any) => showToast(err?.message || 'Could not load documents.', 'error'))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, []);

  return (
    <DataGrid
      columns={[
        { key: 'documentName', title: 'Document Name' },
        { key: 'fileName', title: 'File Name' },
        { key: 'createdDate', title: 'Created Date' }
      ]}
      data={rows}
      loading={loading}
      exportFileName="ResearchProjectFormDocument"
      onAdd={() => navigate('/ResearchProject/ResearchProjectFormDocumentDetails')}
      onEdit={(row) => navigate(`/ResearchProject/ResearchProjectFormDocumentDetails/${row.id ?? row.ID}`)}
    />
  );
};

export default ResearchProjectFormDocumentList;

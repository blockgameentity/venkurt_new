import { useState, useEffect } from 'react';
import { Card } from './ui/card';
import { invoke } from '@tauri-apps/api/core';

const CardList = ({ searchTerm }: { searchTerm: string }) => {
  const [filesList, setFilesList] = useState<string[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchData = async () => {
      try {
        // todo: make it read the metadata of the files and then display shit like name, description, source, etc.
        const contents = await invoke('read_directory', { path: './modules' });
        setFilesList(contents as string[]); // Assuming the result is a list of file names
      } catch (err) {
        setError("Failed to load files");
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  if (loading) {
    return <p>Loading...</p>;
  }

  if (error) {
    return <p>{error}</p>;
  }

  // Filter files based on search term
  const filteredFiles = filesList.filter((file) =>
    file.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="grid grid-cols-3 gap-4">
      {filteredFiles.length === 0 ? (
        <p>No files match the search criteria.</p>
      ) : (
        filteredFiles.map((file) => (
          <Card key={file} className="relative p-4 shadow-md" style={{ width: '10rem' }}>
            <h3 className="text-lg font-semibold">
              {file.slice(0, file.lastIndexOf('.dll'))}
            </h3>
          </Card>
        ))
      )}
    </div>
  );
};

export default CardList;

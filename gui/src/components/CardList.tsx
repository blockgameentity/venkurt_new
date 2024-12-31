import { useState, useEffect } from 'react';
import { Button } from './ui/button';
import { Card } from './ui/card';
import { invoke } from '@tauri-apps/api/core';

const CardList = () => {
  const [filesList, setFilesList] = useState<string[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [enabledFiles, setEnabledFiles] = useState<{ [key: string]: boolean }>({});

  useEffect(() => {
    const fetchData = async () => {
      try {
        // Call the Rust function to read the directory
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

  const toggleEnable = (file: string) => {
    setEnabledFiles((prev) => ({
      ...prev,
      [file]: !prev[file], // Toggle the enabled state for the clicked file
    }));
  };

  if (loading) {
    return <p>Loading...</p>;
  }

  if (error) {
    return <p>{error}</p>;
  }

  return (
    <div className="grid grid-cols-3 gap-4">
      {filesList.length === 0 ? (
        <p>No files found in the modules folder.</p>
      ) : (
        filesList.map((file) => (
          <Card key={file} className="relative p-4 shadow-md" style={{width: "10rem"}}>
            {/* Checkbox in the top right corner */}
            <input
              type="checkbox"
              checked={enabledFiles[file] || false}
              readOnly
              className="absolute top-2 right-2" style={{backgroundColor: "var(--background)"}}
            />
            <h3 className="text-lg font-semibold">{file}</h3>
            <Button
              variant="outline"
              className="mt-2"
              onClick={() => toggleEnable(file)}
            >
              {enabledFiles[file] ? 'Disable' : 'Enable'}
            </Button>
          </Card>
        ))
      )}
    </div>
  );
};

export default CardList;

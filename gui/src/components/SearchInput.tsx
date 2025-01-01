import React, { useState, type ChangeEvent } from 'react';
import CardList from '@/components/CardList';
import { Input } from '@/components/ui/input';

const ParentComponent: React.FC = () => {
  const [searchTerm, setSearchTerm] = useState<string>('');

  const handleInputChange = (event: ChangeEvent<HTMLInputElement>) => {
    setSearchTerm(event.target.value);
  };

  return (
    <div className="d" style={{ width: '30rem', marginLeft: '1rem' }}>
      <Input
        placeholder="Search"
        value={searchTerm}
        onInput={handleInputChange}
        style={{ marginBottom: '1rem' }}
      />
      <CardList searchTerm={searchTerm} />
    </div>
  );
};

export default ParentComponent;

import { FormField } from '@/components/FormField';
import { Button } from '@/components/Button';

interface ColourFilterProps {
  value: string;
  onChange: (next: string) => void;
  onApply: () => void;
  onClear: () => void;
}

export function ColourFilter({ value, onChange, onApply, onClear }: ColourFilterProps) {
  return (
    <form
      className="colour-filter"
      aria-label="Filter by colour"
      onSubmit={(e) => {
        e.preventDefault();
        onApply();
      }}
    >
      <FormField
        label="Filter by colour"
        name="colour"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder="e.g. White"
      />
      <div className="colour-filter-actions">
        <Button type="submit">Apply</Button>
        <Button type="button" variant="ghost" onClick={onClear}>Clear</Button>
      </div>
    </form>
  );
}

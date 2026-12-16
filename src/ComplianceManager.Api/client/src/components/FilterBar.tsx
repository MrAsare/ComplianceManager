import type { ReactNode } from "react";

interface FilterBarProps {
    children: ReactNode;
    className?: string;
}

function FilterBar({ children, className = "" }: FilterBarProps) {
    return (
        <div className={`${className}`}>
            {children}
        </div>
    );
}

export default FilterBar;

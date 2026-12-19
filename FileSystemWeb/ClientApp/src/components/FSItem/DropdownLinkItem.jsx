import React from 'react';
import {Link} from 'react-router-dom';
import {CDropdownItem} from '@coreui/react';

export default function ({to, href, disabled, children, ...props}) {
    const linkProps = href !== undefined ? {href} : {as: Link, to};

    return (
        <CDropdownItem
            {...linkProps}
            disabled={disabled}
            tabIndex={disabled ? -1 : undefined}
            onClick={disabled ? e => e.preventDefault() : undefined}
            {...props}
        >
            {children}
        </CDropdownItem>
    );
}
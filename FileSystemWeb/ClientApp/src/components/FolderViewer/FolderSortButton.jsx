import React from 'react';
import {CDropdown, CDropdownItem, CDropdownMenu, CDropdownToggle} from '@coreui/react';
import {fileSystemItemSortDirection, fileSystemItemSortType} from '../../constants';
import './FolderSortButton.css';

export default function FolderSortButton({sortBy, onSortByChange}) {
    const isSelected = value => value.type === sortBy.type && value.direction === sortBy.direction;
    const sortOptions = [
        {text: 'Name', type: fileSystemItemSortType.NAME},
        {text: 'Size', type: fileSystemItemSortType.SIZE},
        {text: 'Creation time', type: fileSystemItemSortType.CREATION_TIME},
        {text: 'Last write time', type: fileSystemItemSortType.LAST_WRITE_TIME},
        {text: 'Last access time', type: fileSystemItemSortType.LAST_ACCESS_TIME},
    ].flatMap(({text, type}) => [
        {text: `${text} ASC`, value: {type, direction: fileSystemItemSortDirection.ASC}},
        {text: `${text} DESC`, value: {type, direction: fileSystemItemSortDirection.DESC}},
    ]);

    return (
        <CDropdown className="folder-sort-button-container" alignment="end">
            <CDropdownToggle color="secondary" caret={false}>
                <i className="fas fa-sort"/>
            </CDropdownToggle>
            <CDropdownMenu>
                {sortOptions.map(({text, value}) => (
                    <CDropdownItem as="button" key={text} active={isSelected(value)}
                                   onClick={() => typeof onSortByChange === 'function' && onSortByChange(value)}>
                        {text}
                    </CDropdownItem>
                ))}
            </CDropdownMenu>
        </CDropdown>
    );
}

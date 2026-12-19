import React from 'react';
import {CDropdown, CDropdownDivider, CDropdownItem, CDropdownMenu, CDropdownToggle} from '@coreui/react';
import DropdownLinkItem from './DropdownLinkItem';
import {useAuth} from '../../contexts/AuthContext';
import formatUrl from "../../Helpers/formatUrl";

export default function ({folder, title, onDelete}) {
    const {user} = useAuth();

    const shareFolderLink = folder.sharedId ?
        `/share/folder/edit/${encodeURIComponent(folder.path)}` :
        `/share/folder/add?path=${encodeURIComponent(folder.path)}`;

    const downloadZipLink = formatUrl({ resource: '/api/folders/zip', path: folder.path });

    return (
        <CDropdown alignment="end">
            <CDropdownToggle color="secondary">
                {title || ''}
            </CDropdownToggle>
            <CDropdownMenu>
                <DropdownLinkItem disabled={!folder.permission.read} href={downloadZipLink}
                                  download={folder.name} target="_blank" rel="noopener noreferrer">
                    <i className="me-2 fa-solid fa-file-zipper"></i>
                    Download ZIP
                </DropdownLinkItem>
                <CDropdownDivider />
                {user ? (
                    <DropdownLinkItem disabled={!folder.permission.info} to={shareFolderLink}>
                        <i className="me-2 fas fa-share"/>
                        Share
                    </DropdownLinkItem>
                ) : null}
                {onDelete ? (
                    <CDropdownItem as="button" disabled={!folder.permission.write || !folder.deletable}
                                   onClick={() => onDelete(folder)}>
                        <i className="me-2 fas fa-trash"/>
                        Delete
                    </CDropdownItem>
                ) : null}
            </CDropdownMenu>
        </CDropdown>
    );
}
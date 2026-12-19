import React, {useState, useEffect} from 'react';
import {CButton, CFormCheck, CTable} from '@coreui/react';
import useDeleteShareItem from '../../Helpers/useDeleteShareItem';
import {Link} from 'react-router-dom';
import API from '../../Helpers/API';
import {setDocumentTitle} from '../../Helpers/setDocumentTitle';
import './SharesPage.css'

async function load(promise) {
    try {
        const response = await promise;

        if (response.ok) {
            return await response.json();
        }
    } catch (e) {
        console.log(e);
    }

    return null;
}

async function loadShareItems(isFile) {
    try {
        const response = await API.getShareItems(isFile);
        if (response.ok) {
            return await response.json();
        }
    } catch (e) {
        console.log(e);
    }

    return null;
}

export default function () {
    const deleteShareItem = useDeleteShareItem();
    const [state] = useState([{isUnmounted: false}]);
    const [updateItems, setUpdateItems] = useState(0);
    const [shareFiles, setShareFiles] = useState(null);
    const [shareFolders, setShareFolders] = useState(null);
    const [users, setUsers] = useState(null);

    state.updateItems = updateItems;

    useEffect(() => {
        setDocumentTitle('Shares');
        return () => {
            state.isUnmounted = true;
        };
    }, []);

    useEffect(() => {
        loadShareItems(true).then(files => {
            if (!state.isUnmounted && state.updateItems === updateItems && files) setShareFiles(files);
        });
    }, [updateItems]);

    useEffect(() => {
        loadShareItems(false).then(folders => {
            if (!state.isUnmounted && state.updateItems === updateItems && folders) setShareFolders(folders);
        });
    }, [updateItems]);

    useEffect(() => {
        load(API.getAllUsers()).then(users => {
            if (!state.isUnmounted && state.updateItems === updateItems && users) setUsers(users);
        });
    }, [updateItems]);

    function renderShareItem(item) {
        const user = item.userId && users && users.find(u => u.id === item.userId);
        const itemLink = item.isFile ?
            `/file/view?path=${encodeURIComponent(item.id)}` :
            `/?folder=${encodeURIComponent(item.id)}`;
        const editLink = item.isFile ? `/share/file/edit/${item.id}` : `/share/folder/edit/${item.id}`;
        const expiresAt = item.expiresAt && new Date(`${item.expiresAt}Z`);

        return (
            <tr key={item.id}>
                <td>
                    <Link to={itemLink}>{item.name}</Link>
                </td>
                <td className="text-center">
                    <CFormCheck className="share-page-exists-item" checked={item.exists} readOnly/>
                </td>
                <td className="text-center">
                    <CFormCheck checked={item.isListed} readOnly/>
                </td>
                <td>{item.userId ? user && user.name : (
                    <i>PUBLIC</i>
                )}</td>
                <td>{expiresAt ? (
                    <div>
                        {expiresAt.toLocaleString('de-DE', {
                            weekday: 'short',
                            year: 'numeric',
                            month: '2-digit',
                            day: '2-digit',
                            hour: '2-digit',
                            minute: '2-digit',
                            second: '2-digit',
                        })}
                        {expiresAt < new Date() ? (
                            <>
                                <br/>
                                <i>Expired</i>
                            </>
                        ) : null}
                    </div>
                ) : null}</td>
                <td className="shares-page-removable-column">
                    <CFormCheck inline label="info" className="share-page-permission-item"
                                checked={item.permission.info} readOnly/>
                    <CFormCheck inline label="list" className={item.isFile ? 'd-none' : 'share-page-permission-item'}
                                checked={item.permission.list} readOnly/>
                    <CFormCheck inline label="hash" className="share-page-permission-item"
                                checked={item.permission.hash} readOnly/>
                    <CFormCheck inline label="read" className="share-page-permission-item"
                                checked={item.permission.read} readOnly/>
                    <CFormCheck inline label="write" className="share-page-permission-item"
                                checked={item.permission.write} readOnly/>
                </td>
                <td className="text-center">
                    <CButton color="info" className="mb-2 me-2" as={Link} to={editLink}>
                        <i className="fas fa-edit"/>
                    </CButton>
                    <CButton color="danger" className="mb-2 me-2"
                             onClick={() => deleteShareItem(item, () => setUpdateItems(updateItems + 1))}>
                        <i className="fas fa-trash"/>
                    </CButton>
                </td>
            </tr>
        );
    }

    function renderShareItemsTable(items) {
        return (
            <CTable striped>
                <thead>
                <tr>
                    <th>Name</th>
                    <th className="shares-page-header-exists">Exists</th>
                    <th className="shares-page-header-is-listed">Is listed</th>
                    <th className="shares-page-header-user">User</th>
                    <th className="shares-page-header-expires">Expires</th>
                    <th className="shares-page-header-permissions shares-page-removable-column">
                        Permissions
                    </th>
                    <th className="shares-page-header-actions">Actions</th>
                </tr>
                </thead>
                <tbody>
                {items && items.map(renderShareItem)}
                </tbody>
            </CTable>
        );
    }

    return (
        <div id="shares-page-container">
            <div className="float-end m-4" onClick={() => setUpdateItems(updateItems + 1)}>
                <i className="folder-viewer-head-update-icon fa fa-retweet fa-2x"/>
            </div>
            <h2>Share Items</h2>

            <div>
                <h4>Folders</h4>
                {renderShareItemsTable(shareFolders)}
            </div>

            <div>
                <h4>Files</h4>
                {renderShareItemsTable(shareFiles)}
            </div>
        </div>
    );
}
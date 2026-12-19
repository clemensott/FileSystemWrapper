import React, {forwardRef, useImperativeHandle, useRef, useState} from 'react'
import {
    CButton,
    CModal,
    CModalHeader,
    CModalFooter,
    CModalBody,
    CModalTitle,
    CForm,
    CFormLabel,
    CFormInput
} from '@coreui/react';
import formatFileSize from '../../Helpers/formatFileSize';
import API from '../../Helpers/API';
import uploadFile from '../../Helpers/uploadFile';
import sleep from '../../Helpers/sleep'
import {useGlobalRefs} from '../../contexts/GlobalRefsContext';

function formatFile(file) {
    return `${file.name} (${formatFileSize(file.size)})`
}

const modal = forwardRef((props, ref) => {
    const {overrideFileModal, showLoadingModal, closeLoadingModal, showErrorModal} = useGlobalRefs();
    const [promise, setPromise] = useState(null);
    const [suggestedName, setSuggestedName] = useState('');
    const [formattedFileName, setFormattedFileName] = useState(null);
    const [isFileInvalid, setIsFileInvalid] = useState(false);
    const [isNameInvalid, setIsNameInvalid] = useState(false);

    const fileInputRef = useRef();
    const nameInputRef = useRef();

    const closeUploadModal = (uploaded = false) => {
        promise?.resolve(uploaded);
        setPromise(null);
        setSuggestedName('');
    };

    const cancelUploadModal = () => closeUploadModal(false);

    const submit = async () => {
        const file = fileInputRef.current.files.length && fileInputRef.current.files[0];
        const name = nameInputRef.current.value;

        if (!file) setIsFileInvalid(true);
        if (!name) setIsNameInvalid(true);

        if (!file || !name) return;

        try {
            const filePath = promise.folderPath + name;
            const fileExistsResponse = await API.getFileExists(filePath);
            const fileExists = fileExistsResponse.ok && await fileExistsResponse.json();
            if (fileExists && !await overrideFileModal.current.show({name})) {
                return;
            }

            showLoadingModal();
            const response = await uploadFile(promise.folderPath + name, file);
            closeLoadingModal();
            await sleep(300);

            if (response.ok) {
                closeUploadModal(true);
            } else {
                const text = await response.text();
                await showErrorModal(
                    <div>
                        Status: {response.status}
                        <br/>
                        {text}
                    </div>
                );
            }
        } catch (e) {
            closeLoadingModal();
            await showErrorModal(e.message);
        }
    };

    useImperativeHandle(ref, () => ({
        show: (folderPath) => {
            promise && promise.resolve(false);
            return new Promise(resolve => setPromise({
                resolve,
                folderPath
            }));
        },
        close: cancelUploadModal,
    }));

    const onFileChange = e => {
        if (e.target.files.length) {
            setSuggestedName(e.target.files[0].name);
            setFormattedFileName(formatFile(e.target.files[0]));
            setIsFileInvalid(false);
        } else {
            setIsFileInvalid(true);
            setFormattedFileName(null);
        }
    };

    return (
        <CModal visible={!!promise} onClose={cancelUploadModal}>
            <CModalHeader>
                <CModalTitle>Upload file</CModalTitle>
            </CModalHeader>
            <CModalBody>
                <CForm onSubmit={e => {
                    e.preventDefault();
                    return submit();
                }}>
                    <div className="mb-3">
                        <CFormLabel>File</CFormLabel>
                        <CFormInput ref={fileInputRef} type="file"
                                    className={isFileInvalid ? 'is-invalid' : ''} onChange={onFileChange}/>
                    </div>
                    <div className="mb-3">
                        <CFormLabel>Name</CFormLabel>
                        <CFormInput ref={nameInputRef} type="text" defaultValue={suggestedName}
                                    className={`form-control ${isNameInvalid ? 'is-invalid' : ''}`}
                                    onChange={e => setIsNameInvalid(!e.target.value)}/>
                    </div>
                </CForm>
            </CModalBody>
            <CModalFooter>
                <CButton color="primary" onClick={submit}>Upload</CButton>{' '}
                <CButton color="secondary" onClick={cancelUploadModal}>Cancel</CButton>
            </CModalFooter>
        </CModal>
    );
});

export default modal;
import React, {useRef} from 'react';
import {CButton} from '@coreui/react'
import UploadFileModal from '../Modals/UploadFileModal';
import './UploadFileButton.css';

export default function ({path, disabled, onUploaded}) {
    const uploadFileModalRef = useRef();

    const upload = async () => {
        const uploaded = await uploadFileModalRef.current.show(path);
        if (uploaded && typeof onUploaded === 'function') {
            onUploaded();
        }
    };

    return (
        <React.Fragment>
            <div className="folder-viewer-upload-container">
                <CButton color="dark" variant="outline" disabled={disabled} onClick={upload}>
                    <i className="fa fa-upload"/>
                </CButton>
            </div>
            <UploadFileModal ref={uploadFileModalRef}/>
        </React.Fragment>
    );
}
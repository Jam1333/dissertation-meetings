import os
import tempfile
from threading import Lock
import uuid
import torch
import numpy
from dotenv import load_dotenv
from flask import Flask, jsonify, request, render_template
from werkzeug.utils import secure_filename
from pathlib import Path
from speaker_assigner import SpeakerAssigner

load_dotenv()

# Torch configuration
print(f"CUDA available: {torch.cuda.is_available()}")
print(f"CUDA version: {torch.version.cuda}")

torch.serialization.add_safe_globals([
    (numpy._core.multiarray.scalar, "numpy.core.multiarray.scalar"),
    numpy.dtype,
    numpy.dtypes.Float64DType
])

os.environ["TORCH_FORCE_NO_WEIGHTS_ONLY_LOAD"] = "true"

# ENV variables
device = os.getenv("DEVICE")
compute_type = os.getenv("COMPUTE_TYPE")
model_type = os.getenv("MODEL_TYPE");
auth_token = os.getenv("HF_AUTH_TOKEN")

speaker_assigner = SpeakerAssigner(device, compute_type, model_type, auth_token)

app = Flask(__name__)

allowed_extensions = {".wav", ".mp3", ".m4a", ".flac"}

lock = Lock()

@app.get("/ping")
def ping():
    return "pong"

@app.get("/")
def home():
    return render_template("index.html")

def get_phrases(segments):
    phrases = []

    if len(segments) == 0:
        return phrases

    speaker = segments[0].get("speaker", "unknown")

    start = segments[0]["start"]
    end = segments[0]["end"]

    text = segments[0]["text"].strip()

    for seg in segments[1:]:
        current_speaker = seg.get("speaker", "unknown")

        current_start = seg["start"]
        current_end = seg["end"]

        current_text = seg["text"].strip()

        if current_speaker != speaker:
            phrases.append({
                "speaker": speaker,
                "start": start,
                "end": end,
                "text": text
            })

            speaker = current_speaker

            start = current_start
            end = current_end

            text = current_text
        else:
            end = current_end
            text += " " + current_text

    phrases.append({
        "speaker": speaker,
        "start": start,
        "end": end,
        "text": text
    })

    return phrases

def get_phrases_with_embeddings(segments):
    phrases = []

    prev_text = ""

    for seg in segments:
        speaker = seg.get("original_speaker", "unknown")

        assigned_speaker = seg["speaker"]
        similarity = seg["similarity_score"]

        start = seg["start"]
        end = seg["end"]

        text = seg["text"].strip()

        is_reliable = bool(seg["is_reliable"])
        has_contradiction = bool(seg["has_contradiction"])

        if prev_text == text:
            continue

        phrases.append({
            "speaker": speaker,
            "assignedSpeaker": assigned_speaker,
            "similarity": similarity,
            "isReliable": is_reliable,
            "hasContradiction": has_contradiction,
            "start": start,
            "end": end,
            "text": text
        })

        prev_text = text

    return phrases

def try_remove_file(file_path):
    try:
        os.remove(file_path)
        print(f"File '{file_path}' removed successfully.")
    except FileNotFoundError:
        print(f"Error: File '{file_path}' not found.")
    except PermissionError:
        print(f"Error: Permission denied to remove '{file_path}'.")
    except OSError as e:
        print(f"Error removing file '{file_path}': {e}")

@app.post("/transcribe")
def transcribe():
    if "audio" not in request.files:
        return {"error": "No file provided"}, 400
    
    audio = request.files["audio"]
    
    # Validate file properties
    if audio.filename == "":
        return {"error": "No file selected"}, 400
    
    # Validate file type
    if not Path(audio.filename).suffix.lower() in allowed_extensions:
        return {"error": "Unsupported file type"}, 400

    min_speakers_query = request.args.get("minSpeakers")
    max_speakers_query = request.args.get("maxSpeakers")

    # upload_path = f"uploads/{secure_filename(audio.filename)}"
    upload_path = f"uploads/{uuid.uuid1()}-{audio.filename}"

    audio.save(upload_path)
        
    try:
        with lock:
            result = speaker_assigner.assign_speakers(
                upload_path, 
                int(min_speakers_query) if min_speakers_query else None,
                int(max_speakers_query) if min_speakers_query else None
            )
    except Exception as e:
        return {"error": str(e)}, 500
    finally:
        try_remove_file(upload_path)

    return get_phrases(result["segments"])

@app.post("/transcribe-with-samples")
def transcribe_with_samples():
    if "audio" not in request.files or "samples" not in request.files:
        return {"error": "No files provided"}, 400
    
    audio = request.files["audio"]
    
    # Validate file properties
    if audio.filename == "":
        return {"error": "No file selected"}, 400
    
    # Validate file type
    if not Path(audio.filename).suffix.lower() in allowed_extensions:
        return {"error": "Unsupported file type"}, 400

    uploaded_samples = request.files.getlist("samples")
    samples = {}

    for uploaded_sample in uploaded_samples:
        if uploaded_sample.filename != "":
            # filename = secure_filename(uploaded_sample.filename)  # Sanitize the filename
            # sample_upload_path = f"samples/{filename}"

            sample_upload_path = f"samples/{uuid.uuid1()}-{uploaded_sample.filename}"

            uploaded_sample.save(sample_upload_path)

            filename_without_extension = os.path.splitext(uploaded_sample.filename)[0]

            if filename_without_extension not in samples:
                samples[filename_without_extension] = []

            samples[filename_without_extension].append(sample_upload_path)

    min_speakers_query = request.args.get("minSpeakers")
    max_speakers_query = request.args.get("maxSpeakers")

    # upload_path = f"uploads/{secure_filename(audio.filename)}"
    upload_path = f"uploads/{uuid.uuid1()}-{audio.filename}"

    audio.save(upload_path)

    try:
        with lock:
            result = speaker_assigner.assign_speakers_with_embeddings(
                upload_path,
                samples,
                int(min_speakers_query) if min_speakers_query else None,
                int(max_speakers_query) if min_speakers_query else None
            )
    except Exception as e:
        return {"error": str(e)}, 500
    finally:
        try_remove_file(upload_path)

        for _, sample_upload_paths in samples.items():
            for sample_upload_path in sample_upload_paths:
                try_remove_file(sample_upload_path)

    return get_phrases_with_embeddings(result["segments"]);


if __name__ == '__main__':
    app.run(host="0.0.0.0", port=5100)

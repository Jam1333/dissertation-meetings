from tkinter import SE
import whisperx
import torch
import numpy as np
from sklearn.metrics.pairwise import cosine_similarity
from pyannote.audio import Audio
import whisperx.diarize
import librosa
from pyannote.audio import Inference
from pyannote.audio.core.model import Model
from omegaconf import ListConfig

class SpeakerAssigner:
    def __init__(self, device="cpu", compute_type="int8", model="large-v3", hf_token=""):
        self.device = device
        self.hf_token = hf_token
        
        # Initialize Pyannote audio processor
        self.audio = Audio(sample_rate=16000, mono=True)
        
        # Load WhisperX models
        with torch.serialization.safe_globals([ListConfig]):
            self.whisper_model = whisperx.load_model(model, device, compute_type=compute_type)
            self.diarize_model = whisperx.diarize.DiarizationPipeline(use_auth_token=hf_token, device=device)
    
    def extract_speaker_embedding(self, audio_path):
        """Extract speaker embedding from audio file and ensure consistent shape"""
        try:
            from pyannote.audio import Inference
            embedding_model = Inference(
                "pyannote/embedding", 
                use_auth_token=self.hf_token
            )
            # Get the SlidingWindowFeature object
            sliding_window_feature = embedding_model(audio_path)
        
            # Extract the NumPy array from its .data attribute
            embedding = sliding_window_feature.data
        
            # Now you can safely check the shape and manipulate the array
            print(f"Extracted embedding shape: {embedding.shape}")
        
            # Ensure it's a 1D vector. If it's 2D (e.g., from multiple windows), average it.
            if len(embedding.shape) > 1:
                embedding = np.mean(embedding, axis=0)
        
            return embedding.flatten() # Return a flat 1D array
        
        except Exception as e:
            print(f"Error loading pyannote embedding model: {e}")
            return np.zeros(512) # return zeros as a fallback

    def extract_speaker_embeddings(self, audio_path, duration=15.0, step=5.0):
        """Extract multiple embeddings from speaker sample using sliding window approach"""
        try:
            embedding_model = Model.from_pretrained(
                "pyannote/embedding",
                use_auth_token=self.hf_token
            )

            inference = Inference(embedding_model,
                                  window="sliding",
                                  duration=duration,
                                  step=step)

            embeddings = inference(audio_path)
            return embeddings.data

        except Exception as e:
            print(f"Error extracting speaker embeddings with sliding window: {e}")
            return self._extract_speaker_embeddings_fallback(audio_path)
    
    def _extract_speaker_embeddings_fallback(self, audio_path):
        """Fallback method for speaker embeddings using multiple extractions"""
        try:
            from pyannote.audio import Inference
            embedding_model = Inference(
                "pyannote/embedding", 
                use_auth_token=self.hf_token
            )
            
            # Extract multiple embeddings by processing different parts of the audio
            sliding_window_feature = embedding_model(audio_path)
            embeddings = sliding_window_feature.data
            
            # If we have multiple embeddings, return them all
            if len(embeddings.shape) > 1 and embeddings.shape[0] > 1:
                return embeddings
            else:
                # If only one embedding, duplicate it to have something to compare
                return np.stack([embeddings.flatten()] * 3)
                
        except Exception as e:
            print(f"Error in fallback speaker embedding: {e}")
            return self._extract_embedding_mfcc_multiple(audio_path)
    
    def _extract_embedding_mfcc_multiple(self, audio_path):
        """MFCC-based fallback with multiple feature extractions"""
        try:
            y, sr = librosa.load(audio_path, sr=16000)
            
            if len(y) < 4800:  # Minimum 0.3 seconds for multiple extractions
                # If audio is too short, duplicate to create multiple samples
                y = np.tile(y, 3)
            
            # Extract features from different parts of the audio
            n_mfcc = 13
            embeddings = []
            
            # Create multiple feature sets by varying parameters slightly
            for n_fft in [512, 1024]:
                for hop_length in [256, 512]:
                    mfcc = librosa.feature.mfcc(y=y, sr=sr, n_mfcc=n_mfcc, n_fft=n_fft, hop_length=hop_length)
                    mfcc_delta = librosa.feature.delta(mfcc)
                    mfcc_delta2 = librosa.feature.delta(mfcc, order=2)
                    
                    features = np.vstack([mfcc, mfcc_delta, mfcc_delta2])
                    embedding = np.mean(features, axis=1)
                    embeddings.append(embedding.flatten())
            
            return np.array(embeddings)
            
        except Exception as e:
            print(f"Error in MFCC multiple extraction: {e}")
            return np.zeros((3, 39))  # Return multiple zero vectors
    
    def create_speaker_database(self, speaker_samples):
        """Create database of known speaker embeddings using multiple samples per speaker"""
        self.speaker_windows = {}  # Store all window embeddings per speaker
        
        for speaker_name, audio_paths in speaker_samples.items():
            print(f"Extracting multiple embeddings for {speaker_name}...")
            
            embeddings = np.empty((0, 512), dtype=np.float32)

            for audio_path in audio_paths:
                # Extract single embedding for whole audio
                current_embedding = self.extract_speaker_embedding(audio_path)

                # Extract multiple embeddings using sliding window
                current_embeddings = self.extract_speaker_embeddings(audio_path)

                # Concatenate results
                current_embeddings = np.vstack((current_embeddings, current_embedding))
            
                if current_embeddings is not None and len(current_embeddings) > 0:
                    embeddings = np.vstack((embeddings, current_embeddings))
                else:
                    print(f"Warning: Could not extract embeddings for {speaker_name}")
                    # Create dummy embeddings to avoid errors
                    embeddings = np.vstack((embeddings, np.zeros(3, 512)))
            
            print(f"Stored {len(embeddings)} window embeddings for {speaker_name}")

            # Store all window embeddings for this speaker
            self.speaker_windows[speaker_name] = embeddings

        if not self.speaker_windows:
            raise Exception("No speaker embeddings could be created!")
    
    def get_segment_embedding(self, audio_file, start_time, end_time):
        """Extract embedding from a specific segment (same as before)"""
        try:
            from pyannote.audio import Inference
            from pyannote.core import Segment
        
            embedding_model = Inference(
                "pyannote/embedding", 
                use_auth_token=self.hf_token
            )
        
            excerpt = Segment(start_time, end_time)
            sliding_window_feature = embedding_model.crop(audio_file, excerpt)
            embedding = sliding_window_feature.data
        
            if len(embedding.shape) > 1:
                embedding = np.mean(embedding, axis=0)
            embedding = embedding.flatten()
        
            return embedding
            
        except Exception as e:
            print(f"Error extracting segment embedding: {e}")
            return self._get_segment_embedding_fallback(audio_file, start_time, end_time)
    
    def _get_segment_embedding_fallback(self, audio_file, start_time, end_time):
        """Fallback segment embedding extraction"""
        try:
            y, sr = librosa.load(audio_file, sr=16000, offset=start_time, duration=end_time-start_time)
            
            if len(y) < 1600:
                y = np.pad(y, (0, max(0, 1600 - len(y))))
            
            n_mfcc = 13
            mfcc = librosa.feature.mfcc(y=y, sr=sr, n_mfcc=n_mfcc, n_fft=512, hop_length=256)
            mfcc_delta = librosa.feature.delta(mfcc)
            mfcc_delta2 = librosa.feature.delta(mfcc, order=2)
            
            features = np.vstack([mfcc, mfcc_delta, mfcc_delta2])
            embedding = np.mean(features, axis=1)
            
            return embedding.flatten()
            
        except Exception as e:
            print(f"Error in fallback segment embedding: {e}")
            return np.zeros(512)  # Adjust to match expected dimension
    
    def find_best_speaker_match_max_similarity(self, segment_embedding):
        """Find the best matching speaker using MAX similarity across all windows"""
        if segment_embedding is None or not self.speaker_windows:
            return "unknown", 0.0
        
        try:
            segment_embedding = np.array(segment_embedding).flatten()
            best_speaker = "unknown"
            best_similarity = -1.0
            
            for speaker_name, window_embeddings in self.speaker_windows.items():
                # Calculate similarity with each window embedding
                similarities = []
                for window_embedding in window_embeddings:
                    window_embedding = window_embedding.flatten()
                    
                    # Ensure same dimensions
                    min_dim = min(len(segment_embedding), len(window_embedding))
                    seg_emb = segment_embedding[:min_dim]
                    win_emb = window_embedding[:min_dim]
                    
                    # Calculate cosine similarity
                    similarity = cosine_similarity([seg_emb], [win_emb])[0][0]
                    similarities.append(similarity)
                
                # Take the MAX similarity for this speaker
                speaker_max_similarity = max(similarities) if similarities else 0.0
                
                # Update best match if this speaker is better
                if speaker_max_similarity > best_similarity:
                    best_similarity = speaker_max_similarity
                    best_speaker = speaker_name
            
            return best_speaker, best_similarity
            
        except Exception as e:
            print(f"Error in max similarity calculation: {e}")
            return "unknown", 0.0
    
    def find_best_speaker_match_mean_similarity(self, segment_embedding):
        """Alternative: Use mean of window similarities (for comparison)"""
        if segment_embedding is None or not self.speaker_windows:
            return "unknown", 0.0
        
        try:
            segment_embedding = np.array(segment_embedding).flatten()
            best_speaker = "unknown"
            best_similarity = -1.0
            
            for speaker_name, window_embeddings in self.speaker_windows.items():
                similarities = []
                for window_embedding in window_embeddings:
                    window_embedding = window_embedding.flatten()
                    
                    min_dim = min(len(segment_embedding), len(window_embedding))
                    seg_emb = segment_embedding[:min_dim]
                    win_emb = window_embedding[:min_dim]
                    
                    similarity = cosine_similarity([seg_emb], [win_emb])[0][0]
                    similarities.append(similarity)
                
                # Take the MEAN similarity for this speaker
                speaker_mean_similarity = np.mean(similarities) if similarities else 0.0
                
                if speaker_mean_similarity > best_similarity:
                    best_similarity = speaker_mean_similarity
                    best_speaker = speaker_name
            
            return best_speaker, best_similarity
            
        except Exception as e:
            print(f"Error in mean similarity calculation: {e}")
            return "unknown", 0.0

    def assign_speakers_from_samples(self, segments, audio_file, similarity_threshold=0.64, use_max_similarity=True):
        """Assign specific speakers to segments using cosine similarity"""
        print("Assigning specific speakers using cosine similarity...")
        print(f"Using {'MAX' if use_max_similarity else 'MEAN'} similarity strategy")
        
        for segment in segments:
            original_speaker = segment.get("speaker", "unknown")
                
            segment_embedding = self.get_segment_embedding(
                audio_file, segment["start"], segment["end"]
            )
            
            # Choose similarity strategy
            if use_max_similarity:
                assigned_speaker, similarity = self.find_best_speaker_match_max_similarity(segment_embedding)
            else:
                assigned_speaker, similarity = self.find_best_speaker_match_mean_similarity(segment_embedding)
                
            segment["speaker"] = assigned_speaker
            segment["similarity_score"] = float(similarity)
            segment["original_speaker"] = original_speaker
            segment["is_reliable"] = similarity >= similarity_threshold or assigned_speaker == "unknown"
            segment["similarity_strategy"] = "max" if use_max_similarity else "mean"
                
            print(f"Segment: {original_speaker} -> {assigned_speaker} (score: {similarity:.3f}, strategy: {segment['similarity_strategy']})")

    def find_best_assignments(self, segments):
        best_assignments = {}

        for segment in segments:
            if segment["original_speaker"] == "unknown" or not segment["is_reliable"]:
                continue

            if segment["original_speaker"] not in best_assignments or best_assignments[segment["original_speaker"]][1] < segment["similarity_score"]:
                best_assignments[segment["original_speaker"]] = (segment["speaker"], segment["similarity_score"])

        return best_assignments

    def find_contradictions(self, segments):
        best_assignments = self.find_best_assignments(segments)

        for segment in segments:
            if segment["original_speaker"] == "unknown" or not segment["is_reliable"]:
                segment["has_contradiction"] = False
            else:
                segment["has_contradiction"] = best_assignments[segment["original_speaker"]][0] != segment["speaker"]

    def assign_speakers_with_embeddings(self, audio_file, speaker_samples, min_speakers=None, max_speakers=None, similarity_threshold=0.64, use_max_similarity=True):
        """Main function to transcribe and assign speakers"""
        
        # Step 1: Create speaker database using multiple windows
        print("Creating speaker database from samples using sliding window embeddings...")
        self.create_speaker_database(speaker_samples)
        
        # Step 2: Load and transcribe main audio
        print("Loading and transcribing main audio...")
        audio = whisperx.load_audio(audio_file)
        
        # 2.1 Transcribe
        result = self.whisper_model.transcribe(audio)
        
        # 2.2 Align
        model_a, metadata = whisperx.load_align_model(
            language_code=result["language"], device=self.device
        )
        result = whisperx.align(
            result["segments"], model_a, metadata, audio, self.device, 
            return_char_alignments=False
        )
        
        # Step 3: Diarization
        print("Running speaker diarization...")
        diarize_segments = self.diarize_model(audio, min_speakers=min_speakers, max_speakers=max_speakers)
        
        # Step 4: Assign word speakers
        result = whisperx.assign_word_speakers(diarize_segments, result)

        # Step 5: Custom speaker assignment with chosen strategy
        self.assign_speakers_from_samples(result["segments"], audio_file, similarity_threshold, use_max_similarity)

        # Step 6: Find contradictions in speaker assignment
        self.find_contradictions(result["segments"])

        return result

    # ... keep other methods the same

    def assign_speakers(self, audio_path, min_speakers=None, max_speakers=None):
        """Function to transcribe and assign speakers without samples"""
        # Step 1: Transcribe
        audio = whisperx.load_audio(audio_path)
        result = self.whisper_model.transcribe(audio)

        # Step 2: Align timecodes
        model_a, metadata = whisperx.load_align_model(language_code=result["language"], device=self.device)
        result = whisperx.align(result["segments"], model_a, metadata, audio, self.device)

        # Step 3: Diarization
        diarize_segments = self.diarize_model(audio, min_speakers=min_speakers, max_speakers=max_speakers)
        
        result = whisperx.assign_word_speakers(diarize_segments, result)

        return result

from reader import *
import hashlib,struct,numpy as np
base=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
